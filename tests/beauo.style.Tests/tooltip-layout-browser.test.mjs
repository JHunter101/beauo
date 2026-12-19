import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { tmpdir } from "node:os";
import { join } from "node:path";

const browser = process.env.CHROME_PATH;

test("tooltip stays anchored to its trigger in stretched flex and grid layouts", { skip: !browser && "Set CHROME_PATH to a Chromium executable" }, async () => {
    const css = await readFile(new URL("../../beauo.style/Components/Feedback/Tooltip.razor.css", import.meta.url), "utf8");
    const script = await readFile(new URL("../../beauo.style/wwwroot/tooltip.js", import.meta.url), "utf8");
    const scriptUrl = `data:text/javascript;base64,${Buffer.from(script).toString("base64")}`;
    const html = `<!doctype html><style>${css}
        .container { width: 500px; margin: 80px 0; }
        .flex { display: flex; flex-direction: column; }
        .grid { display: grid; }
        button { width: 100px; height: 30px; }
        </style>
        <div class="container flex"><span class="tooltip-anchor"><button>Trigger</button><span class="tooltip" hidden>Helpful text</span></span></div>
        <div class="container grid"><span class="tooltip-anchor"><button>Trigger</button><span class="tooltip" hidden>Helpful text</span></span></div>
        <pre id="result">pending</pre>
        <script type="module">
        import { attach } from "${scriptUrl}";
        const results = [...document.querySelectorAll('.tooltip-anchor')].map(root => {
            const button = root.querySelector('button');
            const popup = root.querySelector('.tooltip');
            attach(root, popup);
            root.dispatchEvent(new PointerEvent('pointerenter', { pointerType: 'mouse' }));
            const trigger = button.getBoundingClientRect();
            const anchor = root.getBoundingClientRect();
            const tooltip = popup.getBoundingClientRect();
            return { triggerWidth: trigger.width, anchorWidth: anchor.width, triggerCenter: (trigger.left + trigger.right) / 2, tooltipCenter: (tooltip.left + tooltip.right) / 2 };
        });
        document.querySelector('#result').textContent = JSON.stringify(results);
        </script>`;
    const profile = await mkdtemp(join(tmpdir(), "beauo-tooltip-layout-"));
    try {
        const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;
        const result = spawnSync(browser, ["--headless", "--disable-gpu", "--no-sandbox", `--user-data-dir=${profile}`, "--virtual-time-budget=1000", "--dump-dom", url], { encoding: "utf8" });
        assert.equal(result.status, 0, result.stderr);
        const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
        assert.ok(match, result.stdout || result.stderr);
        const states = JSON.parse(match[1]);
        assert.equal(states.length, 2);
        for (const state of states) {
            assert.ok(Math.abs(state.anchorWidth - state.triggerWidth) < 1, JSON.stringify(state));
            assert.ok(Math.abs(state.tooltipCenter - state.triggerCenter) < 1, JSON.stringify(state));
        }
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
    }
});
