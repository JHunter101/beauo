import { test } from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { runInNewContext } from "node:vm";

async function routeScript(file) {
    const html = await readFile(new URL(`../../Web.Client/wwwroot/${file}`, import.meta.url), "utf8");
    const scripts = [...html.matchAll(/<script>([\s\S]*?)<\/script>/g)];
    const script = scripts.find(match => match[1].includes("routeRoots"));
    assert.ok(script, `Route script missing from ${file}`);
    return script[1];
}

for (const prefix of ["", "/beauo"]) {
    for (const suffix of ["", "/"]) {
        const path = `${prefix}/svg-cheat-sheet${suffix}`;
        test(`cheat sheet assets resolve under application base for ${path}`, async () => {
            let base;
            const document = {
                createElement: () => ({}),
                head: { append: element => { base = element.href; } }
            };
            runInNewContext(await routeScript("index.html"), { window: { location: { pathname: path } }, document });
            assert.equal(base, `${prefix}/`);
            assert.equal(new URL("_content/beauo.style/icons/check.svg", `https://example.test${base}`).pathname,
                `${prefix}/_content/beauo.style/icons/check.svg`);
        });

        test(`GitHub Pages redirects cheat sheet to application base for ${path}`, async () => {
            let redirect;
            const location = { pathname: path, search: "", hash: "", replace: value => { redirect = value; } };
            runInNewContext(await routeScript("404.html"), { window: { location } });
            assert.equal(redirect, `${prefix}/?/svg-cheat-sheet`);
        });
    }
}
