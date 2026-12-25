import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { tmpdir } from "node:os";
import { join } from "node:path";

const browser = process.env.CHROME_PATH;

for (const width of [320, 768, 1280]) {
    test(`CSS token tabs wrap without horizontal scrolling at ${width}px`, { skip: !browser && "Build Web.Client and set CHROME_PATH to a Chromium executable" }, async () => {
        const configuration = process.env.CSS_BUILD_CONFIGURATION ?? "Debug";
        const tabsCss = await readFile(new URL(`../../beauo.style/obj/${configuration}/net11.0/scopedcss/Components/Layout/Tabs/Tabs.razor.rz.scp.css`, import.meta.url), "utf8");
        const pageCss = await readFile(new URL(`../../Web.Client/obj/${configuration}/net11.0/scopedcss/Pages/CssTokenCheatSheet.razor.rz.scp.css`, import.meta.url), "utf8");
        const pageScope = pageCss.match(/\.css-token-tabs\[(b-[\w]+)\]/)?.[1];
        const tabsScope = tabsCss.match(/\.tab-list\[(b-[\w]+)\]/)?.[1];
        assert.ok(pageScope && tabsScope, "Expected scoped CSS for the page and tabs");
        const labels = ["CSS classes (300)", "CSS properties (100)", "CSS variables (100)", "Spacing sizes (40)", "Palette colors (20)", "Semantic colors (20)", "Utility prefixes (10)"];
        const html = `<!doctype html><style>${tabsCss}\n${pageCss}
            :root { --size-4x: 4px; --size-16x: 16px; --rgb-main-fg: 0,0,0; }
            body { margin: 0; font: 16px/1.5 Arial, sans-serif; }
            .fixture { width: ${width}px; }
            </style>
            <div class="fixture css-token-tabs" ${pageScope}><div class="tabs" ${tabsScope}><div class="tab-list" role="tablist" ${tabsScope}>
            ${labels.map(label => `<button role="tab" ${tabsScope}>${label}</button>`).join("")}
            </div></div></div>
            <output id="result">pending</output>
            <script>
            const list = document.querySelector('[role=tablist]');
            const buttons = [...list.querySelectorAll('button')];
            document.querySelector('#result').textContent = JSON.stringify({ width: list.clientWidth, scrollWidth: list.scrollWidth,
                rows: new Set(buttons.map(button => Math.round(button.getBoundingClientRect().top))).size,
                count: buttons.length });
            </script>`;
        const profile = await mkdtemp(join(tmpdir(), "beauo-css-tabs-"));
        try {
            const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;
            const result = spawnSync(browser, ["--headless", "--disable-gpu", "--no-sandbox", `--user-data-dir=${profile}`, "--virtual-time-budget=1000", "--dump-dom", url], { encoding: "utf8", timeout: 30000 });
            assert.equal(result.status, 0, result.error?.message ?? result.stderr);
            const match = result.stdout.match(/<output id="result">([^<]+)<\/output>/);
            assert.ok(match, result.stdout || result.stderr);
            const state = JSON.parse(match[1]);
            assert.equal(state.count, 7);
            assert.ok(state.scrollWidth <= state.width + 1, `Tabs overflow: ${JSON.stringify(state)}`);
            if (width === 320) assert.ok(state.rows > 1, `Tabs did not wrap: ${JSON.stringify(state)}`);
            if (width === 1280) assert.equal(state.rows, 1);
        } finally {
            await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
        }
    });
}
