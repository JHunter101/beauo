import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { tmpdir } from "node:os";
import { join } from "node:path";

const browser = process.env.CHROME_PATH;

test("toast tracks a touch drag and returns after a short swipe in the browser", { skip: !browser && "Set CHROME_PATH to a Chromium executable" }, async () => {
    const swipe = await readFile(new URL("../../beauo.style/wwwroot/swipe.js", import.meta.url), "utf8");
    const swipeUrl = `data:text/javascript;base64,${Buffer.from(swipe).toString("base64")}`;
    const toast = (await readFile(new URL("../../beauo.style/wwwroot/toast.js", import.meta.url), "utf8"))
        .replace('"./swipe.js"', `"${swipeUrl}"`);
    const toastUrl = `data:text/javascript;base64,${Buffer.from(toast).toString("base64")}`;
    const css = await readFile(new URL("../../beauo.style/Components/Feedback/ToastItem.razor.css", import.meta.url), "utf8");
    const html = `<!doctype html><style>${css}</style><div class="toast">Toast</div><pre id="result">pending</pre>
        <script type="module">
        import { attach } from "${toastUrl}";
        const element = document.querySelector('.toast');
        element.setPointerCapture = () => {};
        let dismissals = 0;
        attach(element, { invokeMethodAsync: () => dismissals++ }, null);
        const fire = (type, x) => element.dispatchEvent(new PointerEvent(type, { bubbles: true, pointerId: 1, pointerType: 'touch', isPrimary: true, clientX: x }));
        fire('pointerdown', 0);
        fire('pointermove', 40);
        const dragged = new DOMMatrix(getComputedStyle(element).transform);
        fire('pointerup', 40);
        getComputedStyle(element).transform;
        const animations = element.getAnimations();
        animations.forEach(animation => animation.finish());
        const restored = new DOMMatrix(getComputedStyle(element).transform);
        fire('pointerdown', 0);
        fire('pointermove', 100);
        fire('pointerup', 100);
        document.querySelector('#result').textContent = JSON.stringify({ x: dragged.m41, rotation: dragged.m12, restoredX: restored.m41, dismissals, animations: animations.length });
        </script>`;
    const profile = await mkdtemp(join(tmpdir(), "beauo-toast-swipe-"));
    try {
        const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;
        const result = spawnSync(browser, ["--headless", "--disable-gpu", "--no-sandbox", `--user-data-dir=${profile}`, "--virtual-time-budget=1000", "--dump-dom", url], { encoding: "utf8" });
        assert.equal(result.status, 0, result.stderr);
        const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
        assert.ok(match, result.stdout || result.stderr);
        const state = JSON.parse(match[1]);
        assert.ok(Math.abs(state.x - 40) < 0.1, `Expected 40px drag, got ${state.x}`);
        assert.ok(state.rotation > 0, "Expected the dragged toast to tilt");
        assert.equal(state.animations, 1, "Expected a snap-back transition");
        assert.ok(Math.abs(state.restoredX) < 0.1, `Expected toast to return, got ${state.restoredX}`);
        assert.equal(state.dismissals, 1);
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
    }
});
