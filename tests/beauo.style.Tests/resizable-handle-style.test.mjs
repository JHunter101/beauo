import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { test } from "node:test";

const stylesheet = await readFile(new URL("../../beauo.style/Components/Layout/ResizableHandle.razor.scss", import.meta.url), "utf8");

test("resizable handle uses a quiet divider with stronger hover and focus states", () => {
    assert.match(stylesheet, /flex:\s*0 0 24px/);
    assert.doesNotMatch(stylesheet, /(?:\.resizable-handle|&)::after/);
    assert.match(stylesheet, /&\.vertical::before\s*\{[^}]*left:\s*50%;[^}]*width:\s*1px;/s);
    assert.match(stylesheet, /&\.horizontal::before\s*\{[^}]*top:\s*50%;[^}]*height:\s*1px;/s);
    assert.match(stylesheet, /tokens\.variable\("FgColorVar",\s*"GreyLight"\)/);
    assert.match(stylesheet, /tokens\.variable\("FgColorVar",\s*"Blue"\)/);
    assert.match(stylesheet, /&:hover::before,\s*&:focus-visible::before\s*\{/);
    assert.match(stylesheet, /width:\s*2px/);
    assert.match(stylesheet, /height:\s*2px/);
    assert.match(stylesheet, /outline:\s*2px solid currentColor/);
});
