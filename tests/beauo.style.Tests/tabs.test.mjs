import { readFile } from "node:fs/promises";
import { test } from "node:test";
import assert from "node:assert/strict";

const source = await readFile(new URL("../../beauo.style/wwwroot/tabs.js", import.meta.url), "utf8");
const { attach } = await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`);

function fixture() {
    const listeners = new Map();
    let observer;
    globalThis.MutationObserver = class {
        constructor(callback) { this.callback = callback; this.observed = []; observer = this; }
        observe(element, options) { this.observed.push({ element, options }); }
        disconnect() { this.disconnected = true; }
    };
    const tabs = [false, true, false].map(disabled => ({
        disabled,
        clicks: 0,
        focused: false,
        click() { this.clicks++; },
        focus() { this.focused = true; },
        closest() { return this; },
    }));
    const list = {
        addEventListener: (name, handler) => listeners.set(name, handler),
        removeEventListener: name => listeners.delete(name),
        querySelectorAll: () => tabs,
    };
    const panels = [
        { id: "panel-b", dataset: { beauoTabOwner: "owner" } },
        { id: "nested", dataset: { beauoTabOwner: "other" } },
        { id: "panel-a", dataset: { beauoTabOwner: "owner" } },
    ];
    const host = { querySelectorAll: () => panels };
    const calls = [];
    const dotnet = { invokeMethodAsync: (...args) => { calls.push(args); return Promise.resolve(); } };
    const fire = (key, target = tabs[0]) => {
        const event = { key, target, prevented: false, preventDefault() { this.prevented = true; } };
        listeners.get("keydown")?.(event);
        return event;
    };
    return { list, tabs, fire, listeners, host, calls, dotnet, observer: () => observer };
}

test("arrow and boundary keys focus and activate enabled tabs, wrapping", () => {
    const f = fixture();
    const controller = attach(f.list, f.host, "owner", f.dotnet);
    assert.equal(f.fire("ArrowRight").prevented, true);
    assert.equal(f.tabs[2].clicks, 1);
    assert.equal(f.tabs[2].focused, true);
    f.fire("ArrowLeft");
    assert.equal(f.tabs[2].clicks, 2);
    f.fire("Home", f.tabs[2]);
    assert.equal(f.tabs[0].clicks, 1);
    f.fire("End");
    assert.equal(f.tabs[2].clicks, 3);
    controller.dispose();
});

test("unrelated keys are not intercepted and disposal removes the listener", () => {
    const f = fixture();
    const controller = attach(f.list, f.host, "owner", f.dotnet);
    assert.equal(f.fire("Tab").prevented, false);
    assert.equal(f.tabs[2].clicks, 0);
    controller.dispose();
    assert.equal(f.listeners.size, 0);
    assert.equal(f.observer().disconnected, true);
});

test("panel order is synchronized without including nested groups", () => {
    const f = fixture();
    const controller = attach(f.list, f.host, "owner", f.dotnet);
    assert.deepEqual(f.calls[0], ["SynchronizeOrder", ["panel-b", "panel-a"]]);
    assert.ok(f.observer().observed.some(item => item.element === f.host && item.options.attributeFilter.includes("data-order-version")));
    assert.ok(f.observer().observed.some(item => item.element === f.list && item.options.attributeFilter.includes("disabled")));
    f.observer().callback();
    assert.equal(f.calls.length, 2);
    controller.dispose();
});