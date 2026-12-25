import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, readFile, rm } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { tmpdir } from "node:os";
import { join } from "node:path";

const browser = process.env.CHROME_PATH;

test("column search icons align with sortable and plain headings", { skip: !browser && "Set CHROME_PATH to a Chromium executable" }, async () => {
    const tableCss = await readFile(new URL("../../beauo.style/Components/Data/DataTable.razor.css", import.meta.url), "utf8");
    const selectCss = await readFile(new URL("../../beauo.style/Components/Forms/MultiSelect.razor.css", import.meta.url), "utf8");
    const html = `<!doctype html><style>${tableCss}\n${selectCss}
        :root { --size-4x: 4px; --size-12x: 12px; --rgb-main-fg: 0,0,0; }
        body { font: 16px/1.5 Arial, sans-serif; }
        </style>
        <div class="data-table"><table><thead><tr>
          <th><div class="column-heading"><button class="sort-button"><span class="heading">Name</span><svg class="sort-indicator" viewBox="0 0 16 16"></svg></button><div class="column-search"><div class="multi-select-controls compact"><button class="multi-select-trigger" aria-expanded="false"><svg viewBox="0 0 16 16" width="16" height="16"></svg></button></div></div></div></th>
          <th><div class="column-heading"><span class="heading">Role</span><div class="column-search"><div class="multi-select-controls compact"><button class="multi-select-trigger" aria-expanded="false"><svg viewBox="0 0 16 16" width="16" height="16"></svg></button></div></div></div></th>
        </tr></thead></table></div>
        <pre id="result">pending</pre>
        <script>
        const results = [...document.querySelectorAll('th')].map(th => {
            const heading = th.querySelector('.heading').getBoundingClientRect();
            const icon = th.querySelector('.multi-select-trigger svg').getBoundingClientRect();
            const wrapper = th.querySelector('.column-heading').getBoundingClientRect();
            const search = th.querySelector('.column-search').getBoundingClientRect();
            return { headingCenter: (heading.top + heading.bottom) / 2, iconCenter: (icon.top + icon.bottom) / 2, wrapper: wrapper.toJSON(), search: search.toJSON(), display: getComputedStyle(th.querySelector('.column-heading')).display };
        });
        document.querySelector('#result').textContent = JSON.stringify(results);
        </script>`;
    const profile = await mkdtemp(join(tmpdir(), "beauo-datatable-layout-"));
    try {
        const url = `data:text/html;base64,${Buffer.from(html).toString("base64")}`;
        const result = spawnSync(browser, ["--headless", "--disable-gpu", "--no-sandbox", `--user-data-dir=${profile}`, "--virtual-time-budget=1000", "--dump-dom", url], { encoding: "utf8" });
        assert.equal(result.status, 0, result.stderr);
        const match = result.stdout.match(/<pre id="result">([^<]+)<\/pre>/);
        assert.ok(match, result.stdout || result.stderr);
        const states = JSON.parse(match[1]);
        assert.equal(states.length, 2);
        for (const state of states) {
            assert.ok(Math.abs(state.headingCenter - state.iconCenter) <= 1, JSON.stringify(state));
        }
    } finally {
        await rm(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 100 });
    }
});
