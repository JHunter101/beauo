import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { tmpdir } from "node:os";
import { join } from "node:path";

const browser = process.env.CHROME_PATH;

test("tooltip stays anchored to its trigger in stretched flex and grid layouts", { skip: !browser && "Set CHROME_PATH to a Chromium executable" }, async () => {
    const css = await readFile(new URL("../../beauo.style/Components/Feedback/Tooltip/Tooltip.razor.css", import.meta.url), "utf8");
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

test("pinning details does not expand the popup beyond its original width", { skip: !browser && "Set CHROME_PATH to a Chromium executable" }, async () => {
    const css = await readFile(new URL("../../beauo.style/Components/Feedback/Tooltip/Tooltip.razor.css", import.meta.url), "utf8");
    const script = await readFile(new URL("../../beauo.style/wwwroot/tooltip.js", import.meta.url), "utf8");
    const scriptUrl = `data:text/javascript;base64,${Buffer.from(script).toString("base64")}`;
    const html = `<!doctype html><style>${css}body { margin: 150px; }</style>
        <span id="root" class="tooltip-anchor"><button>Ability details</button><span id="popup" class="tooltip" data-resize="both" hidden><span id="header" class="tooltip-header tooltip-draggable" tabindex="0"><span class="tooltip-title">Ability details</span><button id="pin" class="tooltip-pin" aria-label="Pin tooltip"><svg class="tooltip-pin-icon"></svg><svg class="tooltip-close-icon"></svg></button></span>This ability applies Hindered for 6 seconds. This is additional information that should wrap inside the tooltip rather than expand on pinning.</span></span>
        <pre id="result">pending</pre><script type="module">
        import { attach } from "${scriptUrl}";
        const root = document.querySelector('#root'), popup = document.querySelector('#popup'), pin = document.querySelector('#pin'), header = document.querySelector('#header');
        const trigger = root.querySelector('button');
        attach(root, popup, pin, header);
        root.dispatchEvent(new PointerEvent('pointerenter', { pointerType: 'mouse' }));
        trigger.focus();
        const before = popup.getBoundingClientRect().width;
        pin.click();
        const after = popup.getBoundingClientRect().width;
        const label = pin.getAttribute('aria-label');
        const left = popup.style.left;
        pin.dispatchEvent(new PointerEvent('pointerdown', { bubbles: true, button: 0, pointerId: 1 }));
        const unmoved = popup.style.left === left;
        pin.focus();
        const focusBefore = document.activeElement === pin;
        await new Promise(requestAnimationFrame);
        pin.click();
        const closed = popup.hidden;
        await new Promise(requestAnimationFrame);
        const focused = document.activeElement === trigger;
        root.dispatchEvent(new PointerEvent('pointerleave', { pointerType: 'mouse' }));
        const remainsClosed = popup.hidden;
        root.dispatchEvent(new PointerEvent('pointerenter', { pointerType: 'mouse' }));
        const reopened = !popup.hidden;
        document.querySelector('#result').textContent = JSON.stringify({ before, after, label, unmoved, closed, focusBefore, focused, remainsClosed, reopened });
        </script>`;
    const profile = await mkdtemp(join(tmpdir(), "beauo-tooltip-width-"));
    try {
        const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;
        const result = spawnSync(browser, ["--headless", "--disable-gpu", "--no-sandbox", `--user-data-dir=${profile}`, "--virtual-time-budget=1000", "--dump-dom", url], { encoding: "utf8" });
        assert.equal(result.status, 0, result.stderr);
        const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
        assert.ok(match, result.stdout || result.stderr);
        const state = JSON.parse(match[1]);
        assert.ok(state.after <= state.before + 1, JSON.stringify(state));
        assert.equal(state.label, "Close tooltip");
        assert.equal(state.unmoved, true);
        assert.equal(state.closed, true);
        assert.equal(state.focusBefore, true);
        assert.equal(state.focused, true);
        assert.equal(state.remainsClosed, true);
        assert.equal(state.reopened, true);
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
    }
});

test("nested pinned tooltips remain visible and support resizing and keyboard movement", { skip: !browser && "Set CHROME_PATH to a Chromium executable" }, async () => {
    const css = await readFile(new URL("../../beauo.style/Components/Feedback/Tooltip/Tooltip.razor.css", import.meta.url), "utf8");
    const script = await readFile(new URL("../../beauo.style/wwwroot/tooltip.js", import.meta.url), "utf8");
    const scriptUrl = `data:text/javascript;base64,${Buffer.from(script).toString("base64")}`;
    const html = `<!doctype html><style>${css}body { margin: 150px; }</style>
        <span id="outer" class="tooltip-anchor"><button>Outer</button><span id="parent" class="tooltip" data-resize="both" hidden>
        <button id="parent-move">Move</button><button id="parent-pin">Pin</button>
        <span id="inner" class="tooltip-anchor"><button>Inner</button><span id="child" class="tooltip" hidden>
        <button id="child-move">Move</button><button id="child-pin">Pin</button>Details</span></span></span></span>
        <pre id="result">pending</pre><script type="module">
        import { attach } from "${scriptUrl}";
        const outer = document.querySelector('#outer'), parent = document.querySelector('#parent');
        const inner = document.querySelector('#inner'), child = document.querySelector('#child');
        const parentPin = document.querySelector('#parent-pin'), childPin = document.querySelector('#child-pin');
        const move = document.querySelector('#parent-move');
        attach(outer, parent, parentPin, move);
        attach(inner, child, childPin, document.querySelector('#child-move'));
        outer.dispatchEvent(new PointerEvent('pointerenter', { pointerType: 'mouse' }));
        parentPin.click();
        const before = parseFloat(parent.style.left);
        move.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowRight', bubbles: true }));
        inner.dispatchEvent(new PointerEvent('pointerenter', { pointerType: 'mouse' }));
        const childTrigger = inner.querySelector('button');
        childTrigger.focus();
        const triggerFocused = document.activeElement === childTrigger;
        childPin.click();
        childPin.focus();
        await new Promise(requestAnimationFrame);
        outer.dispatchEvent(new PointerEvent('pointerleave', { pointerType: 'mouse' }));
        inner.dispatchEvent(new PointerEvent('pointerleave', { pointerType: 'mouse' }));
        const rect = child.getBoundingClientRect();
        const hit = document.elementFromPoint(rect.left + rect.width / 2, rect.top + rect.height / 2);
        const result = { resize: getComputedStyle(parent).resize, triggerFocused,
            parentVisible: !parent.hidden, childVisible: !child.hidden, childReceivesPointer: child.contains(hit) };
        result.focusBefore = document.activeElement.id || document.activeElement.textContent;
        document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
        result.childClosed = child.hidden;
        result.parentStillVisible = !parent.hidden;
        await new Promise(requestAnimationFrame);
        result.focusRestored = document.activeElement === childTrigger;
        result.focusAfter = document.activeElement.id || document.activeElement.textContent;
        inner.dispatchEvent(new PointerEvent('pointerenter', { pointerType: 'mouse' }));
        result.childReopened = !child.hidden && document.activeElement === childTrigger;
        move.focus();
        const childBefore = parseFloat(child.style.left);
        move.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowRight', bubbles: true }));
        result.moved = parseFloat(parent.style.left) - before;
        result.childMoved = parseFloat(child.style.left) - childBefore;
        document.querySelector('#result').textContent = JSON.stringify(result);
        </script>`;
    const profile = await mkdtemp(join(tmpdir(), "beauo-tooltip-interactions-"));
    try {
        const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;
        const result = spawnSync(browser, ["--headless", "--disable-gpu", "--no-sandbox", `--user-data-dir=${profile}`, "--virtual-time-budget=1000", "--dump-dom", url], { encoding: "utf8" });
        assert.equal(result.status, 0, result.stderr);
        const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
        assert.ok(match, result.stdout || result.stderr);
        const state = JSON.parse(match[1]);
        assert.ok(Math.abs(state.moved - 20) < 0.01);
        assert.ok(Math.abs(state.childMoved - 10) < 0.01);
        delete state.moved;
        delete state.childMoved;
        assert.deepEqual(state, { resize: "both", triggerFocused: true, parentVisible: true, childVisible: true, childReceivesPointer: true, focusBefore: "child-pin", childClosed: true, parentStillVisible: true, focusRestored: true, focusAfter: "Inner", childReopened: true });
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
    }
});
