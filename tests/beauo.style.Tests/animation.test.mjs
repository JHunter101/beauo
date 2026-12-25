import { readFile } from "node:fs/promises";
import { test } from "node:test";
import assert from "node:assert/strict";

const source = await readFile(new URL("../../beauo.style/wwwroot/animation.js", import.meta.url), "utf8");
const { waitForAnimation, cancelAnimation } = await import(`data:text/javascript;base64,${Buffer.from(source).toString("base64")}`);

function fixture(name = "flip-b-abc") {
    const listeners = new Map();
    const element = {
        animations: [],
        addEventListener(type, listener) { listeners.set(type, listener); },
        removeEventListener(type) { listeners.delete(type); },
        getAnimations() { return this.animations; },
        fire(type, event) { listeners.get(type)?.(event); }
    };
    if (name) element.animations.push({ animationName: name, playState: "running", effect: { target: element, pseudoElement: null } });
    return { element, listeners };
}

test("waits for the wrapper animation and ignores child and unrelated events", async () => {
    const { element, listeners } = fixture();
    let completed = false;
    const result = waitForAnimation(element, "flip", "test").then(value => { completed = true; return value; });
    element.fire("animationend", { target: {}, animationName: "flip-b-abc", pseudoElement: "" });
    element.fire("animationend", { target: element, animationName: "other", pseudoElement: "" });
    element.fire("animationend", { target: element, animationName: "flip-b-abc", pseudoElement: "::before" });
    await Promise.resolve();
    assert.equal(completed, false);
    element.fire("animationend", { target: element, animationName: "flip-b-abc", pseudoElement: "" });
    assert.equal(await result, "completed");
    assert.equal(listeners.size, 0);
});

test("reports cancellation without completing", async () => {
    const { element, listeners } = fixture();
    const result = waitForAnimation(element, "flip", "test");
    element.fire("animationcancel", { target: element, animationName: "flip-b-abc", pseudoElement: "" });
    assert.equal(await result, "cancelled");
    assert.equal(listeners.size, 0);
});

test("settles immediately when motion is disabled or animation already ended", async () => {
    const disabled = fixture(null);
    assert.equal(await waitForAnimation(disabled.element, "flip", "test"), "completed");
    assert.equal(disabled.listeners.size, 0);
    const finished = fixture();
    finished.element.animations[0].playState = "finished";
    assert.equal(await waitForAnimation(finished.element, "flip", "test"), "completed");
});

test("disposing an observation removes listeners and does not complete the run", async () => {
    const { element, listeners } = fixture();
    const result = waitForAnimation(element, "flip", "test");
    cancelAnimation("test");
    assert.equal(await result, "disposed");
    assert.equal(listeners.size, 0);
});

test("disposal can cancel an observation after its element is detached", async () => {
    const { element, listeners } = fixture();
    const result = waitForAnimation(element, "flip", "run-1");
    cancelAnimation("run-1");
    assert.equal(await Promise.race([result, new Promise(resolve => setTimeout(() => resolve("not cancelled"), 50))]), "disposed");
    assert.equal(listeners.size, 0);
});

test("observation errors remove listeners and surface to the caller", async () => {
    const { element, listeners } = fixture();
    element.getAnimations = () => { throw new Error("browser failure"); };
    await assert.rejects(waitForAnimation(element, "flip", "test"), /browser failure/);
    assert.equal(listeners.size, 0);
    assert.equal(await waitForAnimation(fixture(null).element, "flip", "test"), "completed");
});