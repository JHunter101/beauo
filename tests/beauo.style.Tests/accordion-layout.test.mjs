import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtemp, readFile, rm } from 'node:fs/promises';
import { existsSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const browser = process.env.CHROME_PATH;
const accordionStyles = await readFile(new URL('../../beauo.style/Components/Layout/Accordion/Accordion.razor.scss', import.meta.url), 'utf8');

test('expanded accordion headers retain the hover background', () => {
    const hoverBackground = accordionStyles.match(/button:hover\s*\{\s*background:\s*([^;]+);/);
    const expandedBackground = accordionStyles.match(/button\[aria-expanded="true"\]\s*\{\s*background:\s*([^;]+);/);

    assert.ok(hoverBackground, 'Expected an accordion hover background');
    assert.ok(expandedBackground, 'Expected an expanded accordion header background');
    assert.equal(expandedBackground[1], hoverBackground[1]);
});

test('accordion header actions are separated from the heading by a subtle border', async () => {
    const css = await readFile(new URL('../../beauo.style/Components/Layout/Accordion/Accordion.razor.css', import.meta.url), 'utf8');
    const actions = css.match(/\.panel-header-actions\s*\{([^}]+)\}/);

    assert.ok(actions, 'Expected accordion header action styles');
    assert.match(actions[1], /border-inline-start:\s*1px solid rgba\(var\(--rgb-main-fg\), 0\.2\)/);
});

test('accordion content occupies no space when collapsed and restores its height when expanded', { skip: !browser && 'Set CHROME_PATH to a Chromium executable' }, async () => {
    assert.ok(existsSync(browser), `Chromium executable not found: ${browser}`);
    const css = await readFile(new URL('../../beauo.style/Components/Layout/Accordion/Accordion.razor.css', import.meta.url), 'utf8');
    const html = `<!doctype html><style>
        :root { --size-4x: 4px; --size-8x: 8px; --size-16x: 16px; }
        ${css}
        .panel-content { transition: none !important; }
    </style>
    <section class="panel bordered"><div class="panel-content"><div class="panel-content-inner"><div class="panel-content-body">Details<br>More details</div></div></div></section>
    <pre id="result"></pre><script>
        const panel = document.querySelector('.panel-content');
        const collapsed = panel.getBoundingClientRect().height;
        panel.classList.add('expanded');
        const expanded = panel.getBoundingClientRect().height;
        panel.classList.remove('expanded');
        const closedAgain = panel.getBoundingClientRect().height;
        document.querySelector('#result').textContent = JSON.stringify({ collapsed, expanded, closedAgain });
    </script>`;
    const profile = await mkdtemp(join(tmpdir(), 'beauo-accordion-'));
    try {
        const url = `data:text/html;base64,${Buffer.from(html).toString('base64')}`;
        const result = spawnSync(browser, ['--headless', '--disable-gpu', '--no-sandbox', `--user-data-dir=${profile}`, '--dump-dom', url], { encoding: 'utf8' });
        assert.equal(result.status, 0, result.stderr);
        const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
        assert.ok(match, result.stdout || result.stderr);
        const dimensions = JSON.parse(match[1]);
        assert.equal(dimensions.collapsed, 0);
        assert.ok(dimensions.expanded > 20, `Expected visible content, got ${dimensions.expanded}px`);
        assert.equal(dimensions.closedAgain, 0);
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
    }
});
