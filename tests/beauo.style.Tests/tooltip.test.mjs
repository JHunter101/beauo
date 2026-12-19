import { readFile } from "node:fs/promises";
import { test } from "node:test";
import assert from "node:assert/strict";

const source = await readFile(new URL("../../beauo.style/wwwroot/tooltip.js", import.meta.url), "utf8");
const { calculatePlacement, attach } = await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`);

const viewport = { width: 300, height: 200 };
const tooltip = { width: 80, height: 40 };

function anchor(left, top, width = 20, height = 20) {
    return { left, top, right: left + width, bottom: top + height, width, height };
}

test("placement chooses the first side that fits and keeps the popup in the viewport", () => {
    assert.deepEqual(calculatePlacement(anchor(140, 100), tooltip, viewport), { side: "top", left: 110, top: 52 });
    assert.deepEqual(calculatePlacement(anchor(140, 2), tooltip, viewport), { side: "bottom", left: 110, top: 30 });
    assert.deepEqual(calculatePlacement(anchor(140, 80, 20, 40), { width: 80, height: 100 }, viewport), { side: "right", left: 168, top: 50 });
    assert.deepEqual(calculatePlacement(anchor(270, 80, 20, 40), { width: 80, height: 100 }, viewport), { side: "left", left: 182, top: 50 });
    assert.deepEqual(calculatePlacement(anchor(0, 100), tooltip, viewport), { side: "top", left: 8, top: 52 });
});

test("when no side fits, placement uses the most available space and clamps to the viewport", () => {
    assert.deepEqual(calculatePlacement(anchor(140, 80, 20, 40), { width: 400, height: 300 }, viewport), { side: "right", left: 8, top: 8 });
});

function events() {
    const listeners = new Map();
    return {
        listeners,
        addEventListener(name, callback) { listeners.set(name, callback); },
        removeEventListener(name) { listeners.delete(name); },
        fire(name, event = {}) { listeners.get(name)?.(event); }
    };
}

test("hover and focus keep the tooltip open, Escape dismisses it, and disposal removes listeners", () => {
    const root = events();
    const windowEvents = events();
    const documentEvents = events();
    globalThis.window = Object.assign(windowEvents, { innerWidth: 300, innerHeight: 200 });
    globalThis.document = documentEvents;
    root.getBoundingClientRect = () => anchor(140, 100);
    root.contains = value => value === root;
    const popup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const controller = attach(root, popup);
    root.fire("pointerenter", { pointerType: "mouse" });
    assert.equal(popup.hidden, false);
    assert.equal(popup.dataset.side, "top");
    root.fire("focusin");
    root.fire("pointerleave", { pointerType: "mouse", relatedTarget: null });
    assert.equal(popup.hidden, false);
    documentEvents.fire("keydown", { key: "Escape" });
    assert.equal(popup.hidden, true);
    root.fire("focusout", { relatedTarget: null });
    root.fire("focusin");
    assert.equal(popup.hidden, false);
    controller.dispose();
    assert.equal(root.listeners.size, 0);
    assert.equal(windowEvents.listeners.size, 0);
    assert.equal(documentEvents.listeners.size, 0);
});

test("scrolling or resizing repositions an open tooltip", () => {
    const root = events();
    const windowEvents = events();
    globalThis.window = Object.assign(windowEvents, { innerWidth: 300, innerHeight: 200 });
    globalThis.document = events();
    let rect = anchor(140, 100);
    root.getBoundingClientRect = () => rect;
    root.contains = () => false;
    const popup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const controller = attach(root, popup);
    root.fire("focusin");
    assert.equal(popup.dataset.side, "top");
    rect = anchor(140, 2);
    windowEvents.fire("scroll");
    assert.equal(popup.dataset.side, "bottom");
    assert.equal(popup.style.top, "30px");
    windowEvents.innerWidth = 160;
    windowEvents.fire("resize");
    assert.equal(popup.style.left, "72px");
    controller.dispose();
});