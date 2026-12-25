import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { test } from "node:test";

const buttonStyles = await readFile(new URL("../../beauo.style/Components/Actions/Button/Button.razor.scss", import.meta.url), "utf8");
const alertStyles = await readFile(new URL("../../beauo.style/Components/Feedback/Alert/Alert.razor.scss", import.meta.url), "utf8");

test("destructive button controls use matching theme-aware red surface and foreground tokens", () => {
    const rules = [...buttonStyles.matchAll(/&\[data-destructive="true"\]\s*\{([\s\S]*?)^\s{4}\}/gm)];
    assert.equal(rules.length, 2);

    for (const [, declarations] of rules) {
        assert.match(declarations, /color:\s*rgb\(var\(#\{tokens\.variable\("FgColorVar", "RedDark"\)\}\)\)/);
        assert.match(declarations, /background-color:\s*rgb\(var\(#\{tokens\.variable\("BgColorVar", "Red"\)\}\)\)/);
    }
});

test("alert severity styles target the same element as the rendered severity class", () => {
    for (const severity of ["information", "success", "warning", "error"]) {
        assert.match(alertStyles, new RegExp(`\\.alert\\.${severity}\\s*\\{`));
        assert.doesNotMatch(alertStyles, new RegExp(`\\.alert\\s+\\.${severity}\\s*\\{`));
    }
});

test("alert borders and icon backgrounds use normal palette colors in both themes", () => {
    const accents = {
        information: "blue",
        success: "green",
        warning: "yellow",
        error: "red",
    };

    const lightTheme = alertStyles.slice(0, alertStyles.indexOf('[data-theme="dark"]'));

    for (const [severity, accent] of Object.entries(accents)) {
        const ruleStart = lightTheme.indexOf(`.alert.${severity} {`);
        assert.notEqual(ruleStart, -1);
        const nextRuleStart = lightTheme.indexOf("\n.alert.", ruleStart + 1);
        const declarations = lightTheme.slice(ruleStart, nextRuleStart < 0 ? lightTheme.length : nextRuleStart);
        assert.match(declarations, new RegExp(`--alert-border:\\s*rgb\\(#\\{map\\.get\\(tokens\\.\\$colors, "${accent}"\\)\\}\\)`));
        assert.match(declarations, /--alert-icon:\s*var\(--alert-border\)/);
    }
});

test("dark alerts change colors only and keep the icon surface matched to the border", () => {
    const darkThemeStart = alertStyles.indexOf('[data-theme="dark"]');
    let darkThemeDepth = 0;
    let darkThemeEnd = -1;
    for (let index = alertStyles.indexOf("{", darkThemeStart); index < alertStyles.length; index += 1) {
        if (alertStyles[index] === "{") {
            darkThemeDepth += 1;
        } else if (alertStyles[index] === "}") {
            darkThemeDepth -= 1;
            if (darkThemeDepth === 0) {
                darkThemeEnd = index + 1;
                break;
            }
        }
    }
    const darkTheme = alertStyles.slice(darkThemeStart, darkThemeEnd);
    assert.match(darkTheme, /background:\s*linear-gradient\([\s\S]*rgb\(var\(#\{tokens\.variable\("BgColorVar", "Main"\)\}\)\)/);
    assert.doesNotMatch(darkTheme, /--alert-border\s*:|--alert-icon\s*:/);
    assert.match(alertStyles, /border:\s*1px solid var\(--alert-border\)/);
    assert.match(alertStyles, /\.alert-icon-surface\s*\{\s*fill:\s*var\(--alert-icon\)/);
    assert.match(darkTheme, /\.alert-content\s*\{\s*color:/);
    assert.doesNotMatch(darkTheme, /grid-template-columns:|align-items:|gap:|padding:|border-radius:|border-left-width:|width:|height:|display:|position:|transform:|visibility:|::before|::after|--alert-icon-glyph/);

    for (const severity of ["information", "success", "warning", "error"]) {
        assert.match(darkTheme, new RegExp(`\\.alert\\.${severity}\\s*\\{[\\s\\S]*--alert-accent-rgb:`));
    }
});
