import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtemp, readFile, rm } from 'node:fs/promises';
import { spawnSync } from 'node:child_process';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const browser = process.env.CHROME_PATH;

test('drawers enter from outside the viewport even when reopening during exit', { skip: !browser && 'Set CHROME_PATH to a Chromium executable' }, async () => {
    const source = await readFile(new URL('../../beauo.style/wwwroot/dialog.js', import.meta.url), 'utf8');
    const moduleUrl = `data:text/javascript;base64,${Buffer.from(source).toString('base64')}`;
    const css = await readFile(new URL('../../beauo.style/Components/Feedback/Drawer.razor.css', import.meta.url), 'utf8');
    const html = `<!doctype html><style>${css}</style><pre id="result">pending</pre>
        <script type="module">
        import { setOpen } from "${moduleUrl}";
        try {
            const results = [];
            for (const placement of ['left', 'right', 'top', 'bottom']) {
                const drawer = document.createElement('dialog');
                drawer.className = 'drawer ' + placement;
                drawer.innerHTML = '<header class="drawer-header">Drawer</header><div class="drawer-body">Content</div>';
                document.body.append(drawer);
                setOpen(drawer, true, true);
                getComputedStyle(drawer).transform;
                const opening = drawer.getAnimations().find(animation => animation.transitionProperty === 'transform');
                if (!opening) throw new Error('Missing opening transition for ' + placement);
                opening.finish();
                getComputedStyle(drawer).transform;
                setOpen(drawer, false, true);
                getComputedStyle(drawer).transform;
                const closing = drawer.getAnimations().find(animation => animation.transitionProperty === 'transform');
                if (!closing) throw new Error('Missing closing transition for ' + placement);
                closing.pause();
                closing.currentTime = 100;
                setOpen(drawer, true, true);
                getComputedStyle(drawer).transform;
                const reopening = drawer.getAnimations().find(animation => animation.transitionProperty === 'transform');
                if (!reopening) throw new Error('Missing reopening transition for ' + placement);
                reopening.pause();
                reopening.currentTime = 0;
                const rect = drawer.getBoundingClientRect();
                const outside = placement === 'left' ? rect.right <= 0 : placement === 'right' ? rect.left >= innerWidth : placement === 'top' ? rect.bottom <= 0 : rect.top >= innerHeight;
                results.push({ placement, outside });
                drawer.remove();
            }
            document.querySelector('#result').textContent = JSON.stringify({ results });
        } catch (error) {
            document.querySelector('#result').textContent = JSON.stringify({ error: error.message });
        }
        </script>`;
    const profile = await mkdtemp(join(tmpdir(), 'beauo-drawer-'));
    try {
        const url = `data:text/html;base64,${Buffer.from(html).toString('base64')}`;
        const result = spawnSync(browser, ['--headless', '--disable-gpu', '--no-sandbox', `--user-data-dir=${profile}`, '--virtual-time-budget=1000', '--dump-dom', url], { encoding: 'utf8' });
        assert.equal(result.status, 0, result.stderr);
        const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
        assert.ok(match, result.stdout || result.stderr);
        const state = JSON.parse(match[1]);
        assert.equal(state.error, undefined);
        assert.equal(state.results.length, 4);
        for (const { placement, outside } of state.results) {
            assert.ok(outside, `${placement}: expected the reopened drawer to start outside the viewport`);
        }
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
    }
});
