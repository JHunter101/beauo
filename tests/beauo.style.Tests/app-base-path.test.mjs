import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { runInNewContext } from "node:vm";
import { test } from "node:test";

const html = await readFile(new URL("../../Web.Client/wwwroot/index.html", import.meta.url), "utf8");
const baseScript = [...html.matchAll(/<script>([\s\S]*?)<\/script>/g)]
    .map(match => match[1])
    .find(script => script.includes('document.createElement("base")'));

function baseHref(pathname) {
    assert.ok(baseScript, "index.html should establish the app base before loading assets");
    let base;
    runInNewContext(baseScript, {
        window: { location: { pathname } },
        document: {
            createElement: tagName => ({ tagName }),
            head: { append: element => { base = element; } }
        }
    });
    return base?.href;
}

test("asset base resolves from the app root on root and nested routes", () => {
    assert.equal(baseHref("/"), "/");
    assert.equal(baseHref("/components/feedback/dialog"), "/");
    assert.equal(baseHref("/beauo/components/feedback/tooltip"), "/beauo/");
    assert.equal(baseHref("/beauo/"), "/beauo/");
});
