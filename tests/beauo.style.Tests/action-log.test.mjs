import { readFile } from "node:fs/promises";
import { test } from "node:test";
import assert from "node:assert/strict";

const source = await readFile(new URL("../../beauo.style/wwwroot/action-log.js", import.meta.url), "utf8");
const { attach } = await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`);

function fixture() {
    const listeners = new Map();
    let observer;
    globalThis.ResizeObserver = class {
        constructor(callback) { this.callback = callback; this.observed = new Set(); observer = this; }
        observe(element) { this.observed.add(element); }
        unobserve(element) { this.observed.delete(element); }
        disconnect() { this.observed.clear(); }
    };
    const element = {
        scrollTop: 0, scrollHeight: 300, clientHeight: 100, children: [], firstElementChild: {},
        addEventListener: (name, callback) => listeners.set(name, callback),
        removeEventListener: name => listeners.delete(name),
        querySelectorAll: () => element.children,
    };
    return {
        element, listeners,
        scroll: top => { element.scrollTop = top; listeners.get("scroll")(); },
        resize: () => observer.callback(),
        observer: () => observer,
    };
}

test("follows new entries at bottom but preserves a reader's anchor", () => {
    const f = fixture();
    const row = { offsetTop: 100, offsetHeight: 50, isConnected: true };
    f.element.children = [row];
    const controller = attach(f.element);
    assert.equal(f.element.scrollTop, 200);
    f.element.scrollHeight = 350;
    controller.update();
    assert.equal(f.element.scrollTop, 250);
    f.scroll(110);
    row.offsetTop = 70;
    f.element.scrollHeight = 340;
    controller.update();
    assert.equal(f.element.scrollTop, 80);
    f.scroll(240);
    f.element.scrollHeight = 390;
    controller.update();
    assert.equal(f.element.scrollTop, 290);
    controller.dispose();
    assert.equal(f.listeners.size, 0);
});

test("uses a surviving visible row when the oldest visible entry is evicted", () => {
    const f = fixture();
    const first = { offsetTop: 100, offsetHeight: 50, isConnected: true };
    const next = { offsetTop: 150, offsetHeight: 50, isConnected: true };
    f.element.children = [first, next];
    const controller = attach(f.element);
    f.scroll(110);
    first.isConnected = false;
    next.offsetTop = 100;
    f.element.children = [next];
    controller.update();
    assert.equal(f.element.scrollTop, 60);
    controller.dispose();
});

test("finding visible anchors does not measure every row in a full history", () => {
    const f = fixture();
    let measurements = 0;
    f.element.scrollHeight = 1_000_000;
    f.element.children = Array.from({ length: 10_000 }, (_, i) => ({
        get offsetTop() { measurements++; return i * 100; },
        offsetHeight: 100,
        isConnected: true,
    }));
    const controller = attach(f.element);
    f.scroll(500_000);
    assert.ok(measurements < 50, `Measured ${measurements} rows`);
    controller.dispose();
});

test("layout changes preserve following or the visible reading anchor", () => {
    const f = fixture();
    const row = { offsetTop: 100, offsetHeight: 50, isConnected: true };
    f.element.children = [row];
    const controller = attach(f.element);
    f.element.scrollHeight = 350;
    f.resize();
    assert.equal(f.element.scrollTop, 250);
    f.scroll(110);
    row.offsetTop = 130;
    f.element.scrollHeight = 380;
    f.resize();
    assert.equal(f.element.scrollTop, 140);
    const replacement = {};
    f.element.firstElementChild = replacement;
    controller.update();
    assert.ok(f.observer().observed.has(replacement));
    controller.dispose();
    assert.equal(f.observer().observed.size, 0);
});