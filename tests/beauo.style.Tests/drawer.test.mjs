import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';

const source = await readFile(new URL('../../beauo.style/wwwroot/dialog.js', import.meta.url), 'utf8');
const { enableBackdropDismiss } = await import(`data:text/javascript;base64,${Buffer.from(source).toString('base64')}`);

function dialog(bounds) {
    const listeners = new Map();
    return {
        open: true,
        closeCount: 0,
        addEventListener: (name, callback) => listeners.set(name, callback),
        getBoundingClientRect: () => bounds,
        close() {
            this.closeCount++;
            this.open = false;
        },
        click(event) {
            listeners.get('click')?.(event);
        }
    };
}

test('drawer closes on backdrop clicks but stays open for clicks inside the drawer', () => {
    const drawer = dialog({ left: 0, right: 240, top: 0, bottom: 400 });
    const child = {};
    enableBackdropDismiss(drawer);

    drawer.click({ target: drawer, clientX: 300, clientY: 100 });
    assert.equal(drawer.closeCount, 1);

    const openDrawer = dialog({ left: 0, right: 240, top: 0, bottom: 400 });
    enableBackdropDismiss(openDrawer);
    openDrawer.click({ target: openDrawer, clientX: 200, clientY: 100 });
    openDrawer.click({ target: child, clientX: 300, clientY: 100 });
    assert.equal(openDrawer.closeCount, 0);
});
