import { readFile } from "node:fs/promises";
import { test } from "node:test";
import assert from "node:assert/strict";

const source = await readFile(new URL("../../beauo.style/wwwroot/swipe.js", import.meta.url), "utf8");
const { attachSwipe } = await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`);

function fixture() {
    const listeners = new Map();
    const element = {
        addEventListener: (name, handler) => listeners.set(name, handler),
        removeEventListener: (name, handler) => {
            if (listeners.get(name) === handler) listeners.delete(name);
        },
        setPointerCapture: () => { },
    };
    const event = (x, y, overrides = {}) => ({
        pointerType: "touch", pointerId: 1, clientX: x, clientY: y,
        target: { closest: () => null }, ...overrides,
    });
    return { element, event, listeners, fire: (name, value) => listeners.get(name)?.(value) };
}

test("horizontal swipes report direction only after the threshold and dominant axis", () => {
    const f = fixture();
    const directions = [];
    const controller = attachSwipe(f.element, direction => directions.push(direction));
    f.fire("pointerdown", f.event(0, 0));
    f.fire("pointerup", f.event(79, 0));
    f.fire("pointerdown", f.event(0, 0));
    f.fire("pointerup", f.event(100, 100));
    f.fire("pointerdown", f.event(100, 0));
    f.fire("pointerup", f.event(20, 0));
    f.fire("pointerdown", f.event(0, 0));
    f.fire("pointerup", f.event(80, 0));
    assert.deepEqual(directions, ["left", "right"]);
    controller.dispose();
    assert.equal(f.listeners.size, 0);
});

test("vertical gestures use configurable thresholds and report up or down", () => {
    const f = fixture();
    const directions = [];
    const controller = attachSwipe(f.element, direction => directions.push(direction), { axis: "vertical", threshold: 30 });
    f.fire("pointerdown", f.event(0, 40));
    f.fire("pointerup", f.event(0, 10));
    f.fire("pointerdown", f.event(0, 0));
    f.fire("pointerup", f.event(0, 30));
    assert.deepEqual(directions, ["up", "down"]);
    controller.dispose();
});

test("cancelled, unrelated, mouse and interactive gestures do not trigger actions", () => {
    const f = fixture();
    const directions = [];
    const controller = attachSwipe(f.element, direction => directions.push(direction));
    f.fire("pointerdown", f.event(0, 0, { pointerType: "mouse" }));
    f.fire("pointerup", f.event(100, 0));
    f.fire("pointerdown", f.event(0, 0, { target: { closest: () => ({}) } }));
    f.fire("pointerup", f.event(100, 0));
    f.fire("pointerdown", f.event(0, 0));
    f.fire("pointercancel", f.event(0, 0));
    f.fire("pointerup", f.event(100, 0));
    f.fire("pointerdown", f.event(0, 0));
    f.fire("pointerup", f.event(100, 0, { pointerId: 2 }));
    f.fire("lostpointercapture", f.event(0, 0));
    f.fire("pointerup", f.event(100, 0));
    assert.deepEqual(directions, []);
    controller.dispose();
});
