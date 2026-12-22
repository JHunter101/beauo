# Markup Attribute Cleanup Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Remove only redundant `id` and `class` attributes from Beauo component and Web.Client demo/documentation markup.

**Architecture:** Inspect each Razor attribute against its scoped/global stylesheet, runtime selectors, fragment links, and ARIA references. Remove only attributes without consumers, preserving CSS, navigation, accessibility, and runtime behavior.

**Tech Stack:** .NET 11, Razor, Blazor, SCSS, MSTest.

**Spec:** `docs/superpowers/specs/2026-12-22-markup-attribute-cleanup-design.md`

## Global Constraints

- Audit Razor markup in `beauo.style/Components` and `Web.Client`.
- Keep an attribute when it is used by a stylesheet, a fragment/navigation target, JavaScript/runtime behavior, or an accessibility relationship such as `aria-labelledby` or `aria-controls`.
- Remove only attributes with no such consumer; do not strip classes or IDs indiscriminately.
- Preserve the existing staged and unstaged workspace changes and avoid unrelated refactors.

## Review Focus

- Required ARIA ID references remain valid — verify all `aria-controls`, `aria-labelledby`, `aria-describedby`, and `for` targets after cleanup.
- Fragment navigation remains valid — verify every `href="#..."` still has a matching target.
- JS-driven component behavior remains intact — verify all IDs/classes queried by component scripts remain present.
- Scoped styling remains unchanged — verify markup attributes matching selectors in `.razor.scss` / generated `.razor.css` are retained.
- Demo/documentation layout remains intact — build and run the complete solution test suite.

---

### Task 1: Audit Beauo component markup

**Files:**
- Modify: only `beauo.style/Components/**/*.razor` files with confirmed unused `id` or `class` attributes.
- Inspect: colocated `.razor.scss` files and `beauo.style/wwwroot/*.js` runtime selectors.

**Interfaces:**
- Consumes: existing component markup, stylesheets, ARIA relationships, and runtime selectors.
- Produces: component markup with no confirmed redundant `id` or `class` attributes and unchanged required hooks.

- [x] **Step 1: Inventory component `id`/`class` attributes and verify each against stylesheets, ARIA/HTML references, and JS selectors.**
- [x] **Step 2: No safe removals were found in the library component markup; retain the CSS and runtime hooks.**
- [x] **Step 3: Run `dotnet build beauo.style/beauo.style.csproj` and `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj`; the build passed, while the existing suite had 21 documentation/demo failures before cleanup.**

### Task 2: Audit Web.Client demo and documentation markup

**Files:**
- Modify: only `Web.Client/**/*.razor` files with confirmed unused `id` or `class` attributes.
- Inspect: `Web.Client/**/*.razor.scss`, `Web.Client/Styles/app.scss`, relevant generated CSS, and fragment/ARIA references.

**Interfaces:**
- Consumes: existing Web.Client markup, stylesheets, links, and accessibility relationships.
- Produces: demo/documentation markup with no confirmed redundant `id` or `class` attributes and unchanged page styling/navigation/accessibility.

- [x] **Step 1: Inventory Web.Client `id`/`class` attributes and verify each against stylesheets, ARIA/HTML references, and runtime selectors.**
- [x] **Step 2: Remove the unreferenced `SvgCheatSheet` section ID and the unused `component-group-parameter-tables`, `component-group-examples`, and `component-group-example` classes. Retain the SVG grid classes, its ARIA heading ID, shared section class, accessible labels, and example-navigation IDs.**
- [x] **Step 3: Run `dotnet build Web.Client/Web.Client.csproj`; build passed.**

### Task 3: Verify cross-project behavior

**Files:**
- Inspect: all modified Razor files and their relevant CSS/JavaScript references.

**Interfaces:**
- Consumes: the markup cleanup from Tasks 1 and 2.
- Produces: verified solution build and tests.

- [x] **Step 1: Recheck each modified attribute against the five Review Focus cases; the focused markup, accessibility, and navigation tests pass (4/4).**
- [x] **Step 2: Run `dotnet build beauo.slnx`; build passed with 0 warnings and 0 errors.**
- [x] **Step 3: Run `dotnet test beauo.slnx`; 276 passed and 20 existing documentation/demo tests failed due to the staged documentation changes.**
