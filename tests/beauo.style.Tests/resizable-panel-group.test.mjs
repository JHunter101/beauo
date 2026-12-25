import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';

const source = await readFile(new URL('../../beauo.style/wwwroot/resizable-panel-group.js', import.meta.url), 'utf8');
const { attach } = await import(`data:text/javascript;base64,${Buffer.from(source).toString('base64')}`);

function group(direction, width, height, parent = null) {
    const listeners = new Map();
    const element = {
        parent,
        handles: [],
        classList: { contains: value => value === direction },
        getBoundingClientRect: () => ({ width, height }),
        querySelectorAll: () => element.handles,
        addEventListener: (name, callback) => listeners.set(name, callback),
        removeEventListener: name => listeners.delete(name),
        dispatch(name, event) {
            listeners.get(name)?.(event);
            parent?.dispatch(name, event);
        }
    };
    return element;
}

function handle(owner, index, width, height) {
    const element = {
        dataset: { resizableHandleIndex: String(index) },
        offsetWidth: width,
        offsetHeight: height,
        closest: selector => selector === '[data-resizable-group]' ? owner : selector === '[data-resizable-handle]' ? element : null,
        setPointerCapture() {}
    };
    return element;
}

function pointer(target, x, y) {
    return { target, pointerId: 1, pointerType: 'mouse', button: 0, clientX: x, clientY: y, preventDefault() {} };
}

test('nested handles resize only their own group on their own axis', () => {
    const outer = group('horizontal', 400, 300);
    const inner = group('vertical', 200, 300, outer);
    const outerHandle = handle(outer, 0, 8, 300);
    const innerHandle = handle(inner, 0, 200, 8);
    outer.handles = [outerHandle, innerHandle];
    inner.handles = [innerHandle];
    const outerCalls = [];
    const innerCalls = [];
    const callback = calls => ({ invokeMethodAsync: (...args) => { calls.push(args); return Promise.resolve(); } });
    attach(outer, callback(outerCalls));
    attach(inner, callback(innerCalls));

    inner.dispatch('pointerdown', pointer(innerHandle, 100, 100));
    inner.dispatch('pointermove', pointer(innerHandle, 120, 129.2));
    inner.dispatch('pointerup', pointer(innerHandle, 120, 129.2));
    assert.equal(outerCalls.length, 0);
    assert.equal(innerCalls.length, 1);
    assert.equal(innerCalls[0][0], 'ResizeFromPointer');
    assert.equal(innerCalls[0][1], 0);
    assert.ok(Math.abs(innerCalls[0][2] - 10) < 0.00001);

    outer.dispatch('pointerdown', pointer(outerHandle, 100, 100));
    outer.dispatch('pointermove', pointer(outerHandle, 139.2, 100));
    assert.equal(outerCalls.length, 1);
    assert.ok(Math.abs(outerCalls[0][2] - 10) < 0.00001);
    assert.equal(innerCalls.length, 1);
});
