# Demo Color Token Alignment Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Remove the demo's hard-coded `--docs-*` palette and use the shared theme-aware color tokens directly.

**Architecture:** Keep color roles in the existing shared CSS variables rather than adding another demo-local alias layer. Use semantic token colors for foreground, background, accents, and statuses, and token-based foreground opacity for neutral surfaces, borders, code blocks, and hover states. Preserve the layout's light/dark theme attribute and native color-scheme behavior.

**Tech Stack:** Web.Client Sass, Beauo shared design-token CSS, .NET 11.

**Spec:** `docs/superpowers/specs/2026-12-24-demo-color-token-alignment-design.md`

## Global Constraints

- Do not redesign the demo or change the shared token palette.
- Keep the existing `color-scheme` declarations and theme toggle.
- Edit Sass sources only; generated CSS remains build output.
- No new color token is needed.

## Review Focus

- Both light and dark theme colors remain dynamic through shared semantic variables; validate with the existing theme-toggle test and a Web.Client build.
- The demo no longer declares or references `--docs-*` color variables; verify with a source search. Preserve the non-color `--docs-header-height` layout variable.
- No standalone palette literals remain in the demo Sass; verify with a color-literal search.

---

### Task 1: Replace demo color aliases with shared tokens

**Files:**
- Modify: `Web.Client/Styles/app.scss`
- Modify: `Web.Client/Layout/MainLayout.razor.scss`
- Modify: `Web.Client/Components/Documentation/Sidebar.razor.scss`
- Modify: `Web.Client/Components/Documentation/DocumentationPage.razor.scss`
- Modify: `Web.Client/Components/Documentation/CodeBlock.razor.scss`
- Modify: `Web.Client/Components/Documentation/ComponentExample.razor.scss`
- Modify: `Web.Client/Components/Documentation/ComponentFamilyIndex.razor.scss`
- Modify: `Web.Client/Pages/SvgCheatSheet.razor.scss`
- Modify: `Web.Client/Pages/ComponentDetails/Feedback/Tooltip.razor.scss`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs` (existing `ThemeControlSwitchesTheDocumentationAndExamplesTogether`)

**Interfaces:**
- Consumes: Existing shared variables `--rgb-main-fg`, `--rgb-main-bg`, `--rgb-grey`, `--rgb-blue`, `--rgb-green`, `--rgb-red`, and `--rgb-orange`.
- Produces: Demo Sass styles that use only shared color tokens and retain theme-aware rendering.

- [x] **Step 1: Replace palette values and aliases in Sass sources**

Remove the `--docs-*` color declarations from `app.scss` while retaining `--docs-header-height`. Replace color uses throughout the listed Sass files with shared RGB token variables; use `rgba(var(--rgb-main-fg), <alpha>)` where a subtle neutral surface, hover, border, or code background is needed. Replace remaining standalone error banner colors with shared orange, red, and main foreground/background tokens. Keep `color-scheme` and existing `data-theme` behavior unchanged.

- [x] **Step 2: Run the existing theme behavior test**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj -c Release --filter "FullyQualifiedName~DocumentationSiteTests.ThemeControlSwitchesTheDocumentationAndExamplesTogether"`
Expected: PASS.

- [x] **Step 3: Build Web.Client**

Run: `dotnet build Web.Client/Web.Client.csproj -c Release`
Expected: Build succeeds and Sass generation completes.

- [x] **Step 4: Verify the Sass sources no longer contain demo palette aliases or hard-coded colors**

Run: `rg -g "*.scss" -- "--docs-(ink|paper|surface|muted|line|accent|hover|focus|success|error|code)|#[0-9a-fA-F]{3,8}" Web.Client`
Expected: No matches. Any remaining `rgba()` uses derive from `--rgb-*` tokens.
