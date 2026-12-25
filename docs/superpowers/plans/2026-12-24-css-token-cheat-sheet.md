# CSS Token Cheat Sheet Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a linked documentation page that lists every CSS token from the design-token manifest, grouped by category.

**Architecture:** Embed `beauo.style/DesignTokens/tokens.json` in the Web.Client assembly and render its seven root categories in a standalone Razor page. Reuse shared documentation components and keep token inventory out of hand-maintained markup.

**Tech Stack:** .NET 11, Blazor WebAssembly, Razor, MSTest, bUnit.

**Spec:** `docs/superpowers/specs/2026-12-24-css-token-cheat-sheet-design.md`

## Global Constraints

- Use `beauo.style/DesignTokens/tokens.json` as the source of truth rather than maintaining a second token inventory.
- Do not change package boundaries, token definitions, or existing Styling and tokens content.

## Review Focus

- Ensure all seven manifest categories are rendered, not only the typed class and variable tokens; test all category headings and current entry counts.
- Ensure class tokens without optional style metadata render without blank or misleading values; test both ordinary and style-backed class entries.
- Ensure RGB palette values are represented accurately in their preview and text; test a known color entry.
- Ensure the new page is reachable from the shared sidebar and has the expected route/title; test navigation and route rendering.
- Ensure a missing embedded manifest fails explicitly instead of showing a success-shaped empty page; verify resource inclusion and use an explicit failure if the stream is absent.

---

### Task 1: Add the manifest-backed CSS token cheat sheet

**Files:**
- Create: `Web.Client/Pages/CssTokenCheatSheet.razor`
- Create: `Web.Client/Pages/CssTokenCheatSheet.razor.scss`
- Modify: `Web.Client/Web.Client.csproj`
- Modify: `Web.Client/Components/Documentation/Sidebar.razor`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes: the seven root categories in `tokens.json` (`classes`, `properties`, `variables`, `spacingSizes`, `colors`, `semanticColors`, `utilityPrefixes`).
- Produces: `/css-cheat-sheet`, linked as “CSS token cheat sheet” from the shared sidebar.

- [ ] **Step 1: Write the failing bUnit test**

Add `CssTokenCheatSheetListsManifestCategoriesAndIsLinkedFromSidebar` to `DocumentationSiteTests`. Navigate to `/css-cheat-sheet`; assert the page title is “CSS token cheat sheet”, the sidebar contains `css-cheat-sheet`, all seven category sections render entries, a class without style metadata and an alignment class both render their manifest values, and a known RGB color has a visible swatch and matching channel text.

- [ ] **Step 2: Run the targeted test and verify it fails**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~CssTokenCheatSheetListsManifestCategoriesAndIsLinkedFromSidebar"`
Expected: FAIL because the route and navigation link do not exist yet.

- [ ] **Step 3: Embed and render the manifest**

Embed `../beauo.style/DesignTokens/tokens.json` in `Web.Client.csproj` with the stable logical name `Web.Client.DesignTokens.tokens.json`. Add the page at `/css-cheat-sheet`; read the embedded resource, explicitly fail if it is missing, and render every root category and entry without duplicating token values in Razor markup. Show class/member and CSS values, and a palette swatch alongside RGB values. Use the shared `DocumentationPage`, `Heading`, and `Paragraph` documentation components.

- [ ] **Step 4: Link and style the page**

Add “CSS token cheat sheet” beside the existing SVG cheat sheet link in `Sidebar.razor`. In the colocated SCSS, follow the existing documentation layout and keep the token tables/swatch layout readable at narrow widths.

- [ ] **Step 5: Run the targeted test and verify it passes**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~CssTokenCheatSheetListsManifestCategoriesAndIsLinkedFromSidebar"`
Expected: PASS with all seven categories and representative token values rendered.

- [ ] **Step 6: Build the demo project**

Run: `dotnet build Web.Client/Web.Client.csproj`
Expected: Build succeeds with no errors.
