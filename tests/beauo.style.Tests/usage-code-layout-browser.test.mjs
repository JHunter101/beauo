import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { tmpdir } from "node:os";
import { join } from "node:path";

const browser = process.env.CHROME_PATH;

for (const width of [320, 768, 1280]) {
    test(`usage code keeps wrapping through multiple open and close transitions at ${width}px`, { skip: !browser && "Build Web.Client and set CHROME_PATH to a Chromium executable" }, async () => {
        const files = [
            "../../Web.Client/wwwroot/css/app.css",
            "../../Web.Client/Layout/MainLayout.razor.css",
            "../../Web.Client/Components/Documentation/DocumentationPage.razor.css",
            "../../Web.Client/Components/Documentation/ComponentExample.razor.css",
            "../../Web.Client/Components/Documentation/CodeBlock.razor.css"
        ];
        const styles = await Promise.all(files.map(file => readFile(new URL(file, import.meta.url), "utf8")));
        const markup = await readFile(new URL("../../Web.Client/Components/Documentation/CodeBlock.razor", import.meta.url), "utf8");
        const code = '    <Button Text="A long usage example with several parameters that must remain readable without horizontal scrolling" OnClick="HandleClick" />\n    <Paragraph>' + "LongUnbrokenValue".repeat(30) + '</Paragraph>';
        const escapedCode = code.replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;");
        const block = markup.slice(0, markup.indexOf("@code")).replace("@Code", escapedCode);
        const html = `<!doctype html><style>${styles.join("\n")} .docs-layout { width: ${width}px; max-width: 100%; }</style>
            <div class="docs-layout"><main class="docs-main"><article class="docs-page"><div class="docs-page-content">
            ${[0, 1, 2].map(index => `<section class="component-example" id="example-${index}">${block}</section>`).join("\n")}
            </div></article></main></div><output id="result">pending</output>
            <script>
            const blocks = [...document.querySelectorAll('details')];
            const states = [];
            function record(label) {
                states.push({ label, pageWidth: document.documentElement.clientWidth, pageScrollWidth: document.documentElement.scrollWidth,
                    blocks: blocks.filter(block => block.open).map(block => {
                        const pre = block.querySelector('pre');
                        const code = pre.querySelector('code');
                        const range = document.createRange();
                        range.selectNodeContents(code);
                        const lines = new Set([...range.getClientRects()].map(rect => Math.round(rect.top)));
                        return { width: pre.clientWidth, scrollWidth: pre.scrollWidth, lines: lines.size, text: code.textContent };
                    }) });
            }
            function toggle(index, label) {
                blocks[index].querySelector('summary').click();
                record(label);
            }
            toggle(0, 'open first');
            toggle(1, 'open second');
            toggle(0, 'close first');
            toggle(1, 'close remaining');
            toggle(0, 'reopen first');
            toggle(1, 'reopen second');
            toggle(2, 'open third');
            toggle(1, 'close middle');
            toggle(2, 'close last');
            toggle(0, 'close all');
            toggle(2, 'reopen last');
            document.querySelector('#result').textContent = JSON.stringify(states);
            </script>`;
        const profile = await mkdtemp(join(tmpdir(), "beauo-usage-code-"));
        try {
            const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;
            const result = spawnSync(browser, ["--headless", "--disable-gpu", "--no-sandbox", "--hide-scrollbars", `--window-size=${width},900`, `--user-data-dir=${profile}`, "--virtual-time-budget=3000", "--dump-dom", url], { encoding: "utf8", timeout: 30000, maxBuffer: 4 * 1024 * 1024 });
            assert.equal(result.status, 0, result.error?.message ?? result.stderr);
            const match = result.stdout.match(/<output id="result">([^<]+)<\/output>/);
            assert.ok(match, result.stdout || result.stderr);
            const states = JSON.parse(match[1].replaceAll("&lt;", "<").replaceAll("&gt;", ">").replaceAll("&amp;", "&"));
            assert.deepEqual(states.map(state => state.blocks.length), [1, 2, 1, 0, 1, 2, 3, 2, 1, 0, 1]);
            for (const state of states) {
                assert.ok(state.pageScrollWidth <= state.pageWidth + 1, `Page overflow: ${JSON.stringify(state)}`);
                for (const block of state.blocks) {
                    assert.equal(block.text, code, `Usage text changed: ${state.label}`);
                    assert.ok(block.scrollWidth <= block.width + 1, `Code overflow: ${JSON.stringify(state)}`);
                    assert.ok(block.lines > 2, `Code did not wrap: ${JSON.stringify(state)}`);
                }
            }
        } finally {
            await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
        }
    });
}
