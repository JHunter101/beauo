import { readFile } from "node:fs/promises";
import { test } from "node:test";
import assert from "node:assert/strict";

const source = await readFile(new URL("../../beauo.style/wwwroot/toast.js", import.meta.url), "utf8");
const { attach } = await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`);

function fixture() {
    const listeners = new Map();
    const progress = { style: {} };
    const element = {
        style: {},
        addEventListener: (name, handler) => listeners.set(name, handler),
        removeEventListener: name => listeners.delete(name),
        querySelector: () => progress,
        contains: () => false,
        setPointerCapture: () => { },
    };
    let dismissals = 0;
    const dotnet = { invokeMethodAsync: () => { dismissals++; } };
    return {
        element, progress, dotnet,
        fire: (name, event = {}) => listeners.get(name)?.(event),
        count: () => dismissals,
        listeners,
    };
}

globalThis.requestAnimationFrame = callback => setTimeout(callback, 1);
globalThis.cancelAnimationFrame = clearTimeout;
globalThis.window = { matchMedia: () => ({ matches: false }) };
const sleep = ms => new Promise(resolve => setTimeout(resolve, ms));

test("timed toast pauses while hovered and resumes with remaining time", async () => {
    const f = fixture();
    const controller = attach(f.element, f.dotnet, 80);
    await sleep(20);
    f.fire("mouseenter");
    const progress = f.progress.style.transform;
    await sleep(100);
    assert.equal(f.count(), 0);
    assert.equal(f.progress.style.transform, progress);
    f.fire("mouseleave");
    await sleep(100);
    assert.equal(f.count(), 1);
    controller.dispose();
});

test("swipe dismisses only a completed horizontal touch gesture", () => {
    const f = fixture();
    const controller = attach(f.element, f.dotnet, null);
    const event = (x, y) => ({ pointerType: "touch", pointerId: 1, clientX: x, clientY: y, target: { closest: () => null } });
    f.fire("pointerdown", event(0, 0));
    f.fire("pointerup", event(40, 0));
    f.fire("pointerdown", event(0, 0));
    f.fire("pointerup", event(100, 100));
    f.fire("pointerdown", event(0, 0));
    f.fire("pointercancel");
    f.fire("pointerup", event(100, 0));
    assert.equal(f.count(), 0);
    f.fire("pointerdown", event(0, 0));
    f.fire("pointerup", event(100, 0));
    assert.equal(f.count(), 1);
    controller.dispose();
    assert.equal(f.listeners.size, 0);
});

test("disposing a timed toast cancels the timeout", async () => {
    const f = fixture();
    const controller = attach(f.element, f.dotnet, 20);
    controller.dispose();
    await sleep(40);
    assert.equal(f.count(), 0);
});

test("keyboard focus pauses a countdown until focus leaves", async () => {
    const f = fixture();
    const controller = attach(f.element, f.dotnet, 50);
    f.fire("focusin");
    await sleep(70);
    assert.equal(f.count(), 0);
    f.fire("focusout", { relatedTarget: null });
    await sleep(80);
    assert.equal(f.count(), 1);
    controller.dispose();
});