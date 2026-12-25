# Button Icon-Only Variant Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add an accessible compact icon-only mode to the existing Blazor `Button` component.

**Architecture:** Add an opt-in `IconOnly` parameter to `Button`. Preserve its required `Text` as an `aria-label` while rendering it visually hidden, and use existing icon/loading rendering with tighter sizing. Update the existing button example and bUnit coverage.

**Tech Stack:** .NET 11, Razor, Sass, MSTest, bUnit.

**Spec:** `docs/superpowers/specs/2026-12-24-button-icon-only-design.md`

## Global Constraints

- Keep framework-independent code out of `beauo.style/`.
- Preserve existing public package APIs and binary compatibility.
- Follow `.editorconfig`, nullable reference types, existing naming, and formatting.
- Preserve existing behavior when `IconOnly` is false; add no dependencies or design tokens.

## Review Focus

- Ordinary buttons must keep their visible text and existing appearance: the button's default-mode assertions cover this.
- Icon-only buttons must retain their accessible name while not displaying the label visually: the icon-only test asserts `aria-label`, hidden-label markup, and icon markup.
- Loading must not drop the accessible name when the icon is replaced: the icon-only test can check the label attribute independent of the icon content.
- Split-button toggles must remain operable and appropriately sized: retain existing split-button tests and apply the variant class to the toggle.

---

### Task 1: Add and document the icon-only mode

**Files:**
- Modify: `beauo.style/Components/Actions/Button/Button.razor`
- Modify: `beauo.style/Components/Actions/Button/Button.razor.scss`
- Modify: `Web.Client/Pages/ComponentDetails/Actions/Button.razor`
- Modify: `Web.Client/Components/Documentation/ComponentParameterDocumentation.cs`
- Test: `tests/beauo.style.Tests/ButtonTests.cs`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Produces: `[Parameter] public bool IconOnly { get; set; }` on `Button`; required `Text` is used as the accessible name in this mode.

- [ ] **Step 1: Add the failing bUnit test**

Add `IconOnlyButtonKeepsAccessibleNameAndRendersIconWithoutVisibleText`. Render a button with `Text="Search"`, `IconOnly=true`, and an SVG icon. Assert the native button has `aria-label="Search"`, its visible-text wrapper uses the visually-hidden class, and the icon is rendered. Keep the existing default-mode test verifying visible text.

- [ ] **Step 2: Run the focused test and verify it fails**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --no-restore --filter "FullyQualifiedName~ButtonTests.IconOnlyButtonKeepsAccessibleNameAndRendersIconWithoutVisibleText" -p:BuildProjectReferences=false`
Expected: FAIL because `IconOnly` does not yet exist or the rendering is missing. `BuildProjectReferences=false` avoids rebuilding project outputs currently locked by Visual Studio.

- [ ] **Step 3: Implement the opt-in rendering and sizing**

Add the `IconOnly` parameter. In that mode only, set `aria-label` from `Text` and visually hide the text with a reusable local class; preserve the current `Text` markup when false. Add a modifier class to the primary button and split-action toggle for compact centered square sizing. Do not change icon/loading or click behavior.

- [ ] **Step 4: Add the documented icon-only example**

Show a button using `IconOnly="true"`, a concrete inline icon, and a meaningful `Text` value that serves as its accessible name. Map `IconOnly` to `button-variants` and describe the parameter in `ComponentParameterDocumentation.cs`.

- [ ] **Step 5: Run button component and documentation tests**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --no-restore -p:OutDir=.superpowers/sdd/2026-12-24-button-icon-only/style-tests-output/ --filter "FullyQualifiedName~Button"`
Expected: PASS, including the icon-only rendering, documentation parameters, and updated example count.

- [ ] **Step 6: Build the style project**

Run: `dotnet build beauo.style/beauo.style.csproj`
Expected: Build succeeds with no errors, including the scoped Sass compilation.

- [ ] **Step 7: Build the documentation site**

Run: `dotnet build Web.Client/Web.Client.csproj --no-restore -p:OutDir=.superpowers/sdd/2026-12-24-button-icon-only/web-client-output/`
Expected: Build succeeds; an existing `RZ2012` warning remains in `Tooltip.razor` because its button has no `Text` value.
