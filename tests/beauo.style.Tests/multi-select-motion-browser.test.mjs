import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { tmpdir } from "node:os";
import { join } from "node:path";

const browser = process.env.CHROME_PATH;

test("column filter panel fades in and respects reduced motion", { skip: !browser && "Set CHROME_PATH to a Chromium executable" }, async () => {
    const css = await readFile(new URL("../../beauo.style/obj/Debug/net11.0/scopedcss/Components/Forms/MultiSelect/MultiSelect.razor.rz.scp.css", import.meta.url), "utf8");
    const scopedSelector = css.match(/\.multi-select-panel\[([^\]]+)\]/);
    assert.ok(scopedSelector, "Expected the compiled MultiSelect panel styles to be scoped");
    const scopeAttribute = scopedSelector[1];
    const html = `<!doctype html><style>${css}</style><div class="multi-select-controls" ${scopeAttribute}><button>Filter</button></div><pre id="result">pending</pre>
        <script>
        const controls = document.querySelector('.multi-select-controls');
        const panel = document.createElement('div');
        panel.className = 'multi-select-panel';
        panel.setAttribute('${scopeAttribute}', '');
        controls.append(panel);
        panel.getBoundingClientRect();
        const transition = panel.getAnimations().find(animation => animation.transitionProperty === 'opacity');
        if (!transition) {
            document.querySelector('#result').textContent = JSON.stringify({
                transition: false,
                prefersReducedMotion: matchMedia('(prefers-reduced-motion: reduce)').matches
            });
        } else {
            transition.pause();
            transition.currentTime = transition.effect.getTiming().duration / 2;
            const midpointOpacity = Number(getComputedStyle(panel).opacity);
            transition.finish();
            document.querySelector('#result').textContent = JSON.stringify({
                transition: true,
                prefersReducedMotion: matchMedia('(prefers-reduced-motion: reduce)').matches,
                duration: transition.effect.getTiming().duration,
                midpointOpacity,
                finalOpacity: Number(getComputedStyle(panel).opacity)
            });
        }
        </script>`;
    const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;

    for (const reducedMotion of [false, true]) {
        const profile = await mkdtemp(join(tmpdir(), "beauo-multiselect-motion-"));
        try {
            const args = ["--headless", "--disable-gpu", "--no-sandbox", `--user-data-dir=${profile}`, "--virtual-time-budget=1000", "--dump-dom"];
            if (reducedMotion)
                args.push("--force-prefers-reduced-motion=reduce");
            args.push(url);
            const result = spawnSync(browser, args, { encoding: "utf8" });
            assert.equal(result.status, 0, result.stderr);
            const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
            assert.ok(match, result.stdout || result.stderr);
            const state = JSON.parse(match[1]);
            assert.equal(state.prefersReducedMotion, reducedMotion, JSON.stringify(state));
            if (reducedMotion) {
                assert.equal(state.transition, false, JSON.stringify(state));
            } else {
                assert.equal(state.transition, true, "Expected the panel to start an opacity transition");
                assert.ok(state.duration >= 600 && state.duration <= 800, JSON.stringify(state));
                assert.ok(state.midpointOpacity >= 0.35 && state.midpointOpacity <= 0.65, JSON.stringify(state));
                assert.equal(state.finalOpacity, 1);
            }
        } finally {
            await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
        }
    }
});
