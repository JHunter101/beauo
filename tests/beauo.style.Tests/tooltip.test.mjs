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
        addEventListener(name, callback) {
            if (!listeners.has(name)) listeners.set(name, new Set());
            listeners.get(name).add(callback);
        },
        removeEventListener(name, callback) {
            listeners.get(name)?.delete(callback);
            if (listeners.get(name)?.size === 0) listeners.delete(name);
        },
        fire(name, event = {}) {
            let stopped = false;
            event.stopImmediatePropagation = () => { stopped = true; };
            for (const callback of listeners.get(name) ?? []) {
                callback(event);
                if (stopped) break;
            }
        }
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

test("pinning keeps a tooltip open and permits keyboard movement until dismissed", () => {
    const root = events();
    const pin = events();
    const handle = events();
    const windowEvents = events();
    const documentEvents = events();
    globalThis.window = Object.assign(windowEvents, { innerWidth: 300, innerHeight: 200 });
    globalThis.document = documentEvents;
    root.getBoundingClientRect = () => anchor(140, 100);
    root.contains = () => false;
    pin.setAttribute = (name, value) => { pin[name] = value; };
    const popup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const controller = attach(root, popup, pin, handle);
    root.fire("pointerenter", { pointerType: "mouse" });
    pin.fire("click");
    root.fire("pointerleave", { pointerType: "mouse" });
    assert.equal(popup.hidden, false);
    assert.equal(pin["aria-label"], "Close tooltip");
    handle.fire("keydown", { key: "ArrowRight", preventDefault() {} });
    assert.equal(popup.style.left, "120px");
    windowEvents.fire("scroll");
    assert.equal(popup.style.left, "120px");
    documentEvents.fire("keydown", { key: "Escape" });
    assert.equal(popup.hidden, true);
    controller.dispose();
});

test("the pin control closes a pinned popup even while hovered", () => {
    const root = events();
    const pin = events();
    globalThis.document = events();
    globalThis.window = Object.assign(events(), { innerWidth: 300, innerHeight: 200 });
    root.getBoundingClientRect = () => anchor(140, 100);
    root.contains = () => false;
    pin.setAttribute = (name, value) => { pin[name] = value; };
    const popup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const controller = attach(root, popup, pin);
    root.fire("pointerenter", { pointerType: "mouse" });
    pin.fire("click");
    assert.equal(pin["aria-label"], "Close tooltip");
    pin.fire("click");
    assert.equal(popup.hidden, true);
    assert.equal(pin["aria-label"], "Pin tooltip");
    root.fire("pointerleave", { pointerType: "mouse" });
    root.fire("pointerenter", { pointerType: "mouse" });
    assert.equal(popup.hidden, false);
    controller.dispose();
});

test("hover reopens a closed tooltip even when its trigger retains focus", () => {
    const root = events();
    const pin = events();
    globalThis.document = events();
    globalThis.window = Object.assign(events(), { innerWidth: 300, innerHeight: 200 });
    root.getBoundingClientRect = () => anchor(140, 100);
    root.contains = () => false;
    pin.setAttribute = () => {};
    const popup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const controller = attach(root, popup, pin);
    root.fire("pointerenter", { pointerType: "mouse" });
    root.fire("focusin");
    pin.fire("click");
    pin.fire("click");
    assert.equal(popup.hidden, true);
    root.fire("pointerleave", { pointerType: "mouse" });
    assert.equal(popup.hidden, true);
    root.fire("pointerenter", { pointerType: "mouse" });
    assert.equal(popup.hidden, false);
    globalThis.document.fire("keydown", { key: "Escape" });
    assert.equal(popup.hidden, true);
    root.fire("pointerleave", { pointerType: "mouse" });
    assert.equal(popup.hidden, true);
    root.fire("pointerenter", { pointerType: "mouse" });
    assert.equal(popup.hidden, false);
    controller.dispose();
});

test("a pinned nested tooltip keeps its parent visible and Escape closes the child first", () => {
    const outer = events();
    const inner = events();
    const pin = events();
    const handle = events();
    const documentEvents = events();
    globalThis.document = documentEvents;
    globalThis.window = Object.assign(events(), { innerWidth: 300, innerHeight: 200 });
    outer.getBoundingClientRect = inner.getBoundingClientRect = () => anchor(140, 100);
    const childPopup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const parentPopup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip, contains: value => value === inner };
    outer.contains = value => value === childPopup;
    inner.contains = () => false;
    pin.setAttribute = () => {};
    const parent = attach(outer, parentPopup);
    const child = attach(inner, childPopup, pin, handle);
    outer.fire("pointerenter", { pointerType: "mouse" });
    inner.fire("pointerenter", { pointerType: "mouse" });
    pin.fire("click");
    outer.fire("pointerleave", { pointerType: "mouse" });
    inner.fire("pointerleave", { pointerType: "mouse" });
    assert.equal(parentPopup.hidden, false);
    assert.equal(childPopup.hidden, false);
    documentEvents.fire("keydown", { key: "Escape" });
    assert.equal(childPopup.hidden, true);
    assert.equal(parentPopup.hidden, true);
    child.dispose();
    parent.dispose();
});

test("dragging a pinned tooltip moves it and clamps it to the viewport", () => {
    const root = events();
    const pin = events();
    const handle = events();
    globalThis.document = events();
    globalThis.window = Object.assign(events(), { innerWidth: 300, innerHeight: 200 });
    root.getBoundingClientRect = () => anchor(140, 100);
    root.contains = () => false;
    pin.setAttribute = () => {};
    handle.setPointerCapture = () => {};
    const popup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const controller = attach(root, popup, pin, handle);
    root.fire("pointerenter", { pointerType: "mouse" });
    pin.fire("click");
    handle.fire("pointerdown", { button: 0, pointerId: 1, clientX: 100, clientY: 100, preventDefault() {} });
    handle.fire("pointermove", { pointerId: 1, clientX: 500, clientY: 200 });
    assert.equal(popup.style.left, "212px");
    assert.equal(popup.style.top, "152px");
    handle.fire("pointerup", { pointerId: 1 });
    handle.fire("pointermove", { pointerId: 1, clientX: 100, clientY: 100 });
    assert.equal(popup.style.left, "212px");
    controller.dispose();
});

test("controls can be added and removed after attachment", () => {
    const root = events();
    const pin = events();
    const handle = events();
    globalThis.document = events();
    globalThis.window = Object.assign(events(), { innerWidth: 300, innerHeight: 200 });
    root.getBoundingClientRect = () => anchor(140, 100);
    root.contains = () => false;
    pin.setAttribute = () => {};
    const popup = { hidden: true, style: {}, dataset: {}, getBoundingClientRect: () => tooltip };
    const controller = attach(root, popup);
    root.fire("pointerenter", { pointerType: "mouse" });
    controller.setControls(pin, handle);
    pin.fire("click");
    root.fire("pointerleave", { pointerType: "mouse" });
    assert.equal(popup.hidden, false);
    controller.setControls(null, null);
    assert.equal(popup.hidden, true);
    assert.equal(pin.listeners.size, 0);
    assert.equal(handle.listeners.size, 0);
    controller.dispose();
});
