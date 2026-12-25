# Description Lists and Generalized Documentation Examples Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add reusable semantic description-list components and revise documentation examples to explain how each concrete example applies to the broader use case.

**Architecture:** Add a framework-independent `DescriptionList` component trio rendering native `<dl>`, `<dt>`, and `<dd>` with arbitrary `RenderFragment` content. Register the group in existing documentation catalogs, then use it for actual definition/value pairs while keeping tables, prose, and interaction demonstrations in their proper forms. Audit all component examples and expand only explanations that do not yet generalize their concrete scenarios.

**Tech Stack:** .NET 11, Blazor Razor components, MSTest, bUnit.

**Spec:** `docs/superpowers/specs/2026-12-24-description-list-and-generalized-doc-examples-design.md`

## Global Constraints

- Add reusable `DescriptionList`, `DescriptionListTerm`, and `DescriptionListDescription` components in the framework-independent typography component family. They render `<dl>`, `<dt>`, and `<dd>`, respectively, and accept rendered child content.
- Avoid component-specific visual styling. Compose with existing Beauo components and spacing tokens where needed.
- Use the list in documentation where a term/value relationship is more accurate than prose, cards, or a table.
- Keep concrete samples and explicitly connect each currently narrow example to its broader use case.
- Preserve semantic tables, interaction-focused instructions, and examples already written at the general-use level.
- No new visual theme, page-specific CSS, or changes to design tokens.

## Review Focus

- Arbitrary rendered children (including nested components) must survive in term and description slots; component rendering test asserts native elements and child output.
- Multiple term/description pairs must remain in source order; list integration test asserts all pairings and content.
- Dynamic output summaries must keep their accessible live-announcement attributes while changing to semantic list markup; affected demo tests assert the live region and updated value.
- Grouped component metadata must expose all three source files and parameters without registering hidden child components as standalone examples; catalog tests assert rendered parameter tables and example links.
- Revisions must not change concrete example behavior or values; existing interaction and site tests remain the verification gate.

---

## Files and Responsibilities

- Create `beauo.style/Components/Typography/DescriptionList/DescriptionList.razor`: `<dl>` container with child content and unmatched HTML attributes.
- Create `beauo.style/Components/Typography/DescriptionListTerm/DescriptionListTerm.razor`: `<dt>` child-content wrapper.
- Create `beauo.style/Components/Typography/DescriptionListDescription/DescriptionListDescription.razor`: `<dd>` child-content wrapper.
- Create `tests/beauo.style.Tests/DescriptionListTests.cs`: verify native semantic output and arbitrary rendered child fragments.
- Modify `Web.Client/Components/Documentation/ComponentNavigation.cs`, `ComponentExamplePageCatalog.cs`, and `ComponentParameterDocumentation.cs`: register the DescriptionList route, group the two child component types on its parameter page, and map their ChildContent examples.
- Create `Web.Client/Pages/ComponentDetails/Typography/DescriptionList.razor`: one reference example showing definition terms and rich rendered descriptions.
- Modify `Web.Client/Pages/ComponentDetails/Typography/DateTimeText.razor`, `Web.Client/Pages/SvgCheatSheet.razor`, and `Web.Client/Pages/ComponentDetails/Documentation/Release.razor` for true term/value relationships.
- Modify live value summaries in `Web.Client/Pages/ComponentDetails/Forms/{ButtonGroup,Checkbox,Input,MultiSelect,RadioGroup,Select}.razor`, `Web.Client/Pages/ComponentDetails/Feedback/Loader.razor`, `Web.Client/Pages/ComponentDetails/Data/DataTable.razor`, `Web.Client/Pages/Components/Styling.razor`, and `Web.Client/Pages/FeedbackDemo.razor`.
- Broaden only audited example descriptions in the named forms, feedback, layout, and release documentation pages while retaining their concrete samples.
- Modify focused documentation tests only where markup selectors or expected wording necessarily change.

## Tasks

### Task 1: Add semantic DescriptionList components

**Files:**
- Create: `beauo.style/Components/Typography/DescriptionList/DescriptionList.razor`
- Create: `beauo.style/Components/Typography/DescriptionListTerm/DescriptionListTerm.razor`
- Create: `beauo.style/Components/Typography/DescriptionListDescription/DescriptionListDescription.razor`
- Create: `tests/beauo.style.Tests/DescriptionListTests.cs`

**Interfaces:**
- `DescriptionList`: required `RenderFragment ChildContent`, captures unmatched attributes on `<dl>`.
- `DescriptionListTerm`: required `RenderFragment ChildContent`, renders `<dt>`.
- `DescriptionListDescription`: required `RenderFragment ChildContent`, renders `<dd>`.

- [ ] **Step 1: Write a failing component test**

Add `DescriptionListRendersSemanticPairsWithComponentContent` rendering a real `DescriptionList` with two term/description pairs, including a nested `Text` component in one child. Assert one `<dl>`, two `<dt>`, two `<dd>`, exact order/text, and that an `aria-live="polite"` attribute reaches the `<dl>`.

- [ ] **Step 2: Run the test and verify it fails because the component types do not exist**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~DescriptionListRendersSemanticPairsWithComponentContent"`
Expected: compilation failure naming the missing description-list components.

- [ ] **Step 3: Implement the three components**

Render native semantic tags only; use `RenderFragment` child content, `EditorRequired`, and `AdditionalAttributes` on the list container. Do not add scoped styles.

- [ ] **Step 4: Run the component test**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~DescriptionListRendersSemanticPairsWithComponentContent"`
Expected: PASS.

### Task 2: Register and document the component trio

**Files:**
- Modify: `Web.Client/Components/Documentation/ComponentNavigation.cs`
- Modify: `Web.Client/Components/Documentation/ComponentExamplePageCatalog.cs`
- Modify: `Web.Client/Components/Documentation/ComponentParameterDocumentation.cs` (including `GroupedComponents` and `ParameterExampleIds`)
- Create: `Web.Client/Pages/ComponentDetails/Typography/DescriptionList.razor`
- Modify: `tests/beauo.style.Tests/ComponentParameterDocumentationTests.cs`

**Interfaces:**
- Consumes Task 1 component signatures.
- Produces `/components/typography/description-list`, a live example route with parameter/source sections for all three components, and a visible DescriptionList typography-family entry.

- [ ] **Step 1: Write a failing documentation test**

Add a test rendering `/components/typography/description-list`; assert the `DescriptionList`, `DescriptionListTerm`, and `DescriptionListDescription` parameter tables exist, each source link points to its matching `.razor` file, and the example contains valid definition-list output.

- [ ] **Step 2: Run the test and verify it fails because the route/catalog entries are absent**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~DescriptionListReferenceDocumentsSemanticComposition"`
Expected: FAIL on missing route or parameter documentation.

- [ ] **Step 3: Register the page and grouped components**

Add only `DescriptionList` as a typography navigation item; do not create standalone child routes. Register `DescriptionList`, `DescriptionListTerm`, and `DescriptionListDescription` in `GroupedComponents` for the parent route, map each `ChildContent` parameter to the page's example id, register the page type in `ComponentExamplePageCatalog`, and demonstrate rendered terms/descriptions with reusable generic language.

- [ ] **Step 4: Run focused documentation tests**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~DescriptionListReferenceDocumentsSemanticComposition|FullyQualifiedName~EveryComponentGroupPageDocumentsParametersAndOnlyLinksToLiveExamples|FullyQualifiedName~ParameterTablesCoverEveryPublicParameterForTheirGroupedComponents"`
Expected: PASS.

### Task 3: Apply semantic description lists to actual term/value documentation

**Files:**
- Modify: `Web.Client/Pages/ComponentDetails/Typography/DateTimeText.razor`
- Modify: `Web.Client/Pages/SvgCheatSheet.razor`
- Modify: `Web.Client/Pages/ComponentDetails/Documentation/Release.razor`
- Modify: `Web.Client/Pages/ComponentDetails/Forms/ButtonGroup.razor`, `Checkbox.razor`, `Input.razor`, `MultiSelect.razor`, `RadioGroup.razor`, and `Select.razor`
- Modify: `Web.Client/Pages/ComponentDetails/Feedback/Loader.razor`, `Web.Client/Pages/ComponentDetails/Data/DataTable.razor`, `Web.Client/Pages/Components/Styling.razor`, and `Web.Client/Pages/FeedbackDemo.razor`
- Modify tests in `tests/beauo.style.Tests/DocumentationSiteTests.cs`, `ButtonGroupDocumentationTests.cs`, and relevant focused component documentation tests.

**Interfaces:**
- Consumes Task 1 component signatures.
- Preserve existing routes, testable sample values, and live-region attributes.

- [ ] **Step 1: Add or update consumer-visible tests before markup edits**

Assert DateTimeText values and their explanatory descriptions remain paired; assert the SVG cheat-sheet names/icons are associated by term/description markup; assert release metadata remains readable; and assert dynamic status updates retain their accessible announcement behavior.

- [ ] **Step 2: Run affected tests and verify they fail on the old markup or missing semantic relationships**

Run focused tests covering DateTimeText, SVG cheat-sheet icon associations, release metadata, input/select/multi-select/checkbox/radio/button-group values, DataTable selection, Loader output, generated CSS utility output, and the FeedbackDemo report. Expected: failures name absent `<dl>/<dt>/<dd>` semantics or changed output structure, not test setup errors.

- [ ] **Step 3: Replace only genuine label/value structures**

Use `DescriptionList`, `DescriptionListTerm`, and `DescriptionListDescription` for DateTimeText samples, icon-name associations, release metadata, and suitable live status summaries. Retain actual tables for tabular component indexes and parameter matrices; leave workflow prose and interaction states as prose.

- [ ] **Step 4: Run the affected documentation tests**

Run the same focused selectors. Expected: PASS with existing concrete values, SVG names, release fields, and live-region attributes intact.

### Task 4: Generalize the remaining narrow documentation examples

**Files:**
- Modify only audited example descriptions in `Web.Client/Pages/ComponentDetails/Forms/Select.razor`, `MultiSelect.razor`, `RadioGroup.razor`, `ButtonGroup.razor`, `Checkbox.razor`; `Feedback/Dialog.razor` and `Loader.razor`; `Layout/ResizablePanelGroup.razor`, `Timeline.razor`, `TimelineItem.razor`; `Documentation/Release.razor`, `ReleaseNotesTimeline.razor`; and `Web.Client/Pages/ReleaseNotes.razor`.

**Interfaces:**
- Consumes the documentation copy style in the spec; no API changes.

- [ ] **Step 1: Preserve each specific sample while adding a general-use connection**

For each audited narrow example, keep its concrete scenario/value and add one concise sentence that names a broader applicable use. Examples include delivery speed -> mutually exclusive searchable choices; framework names -> searchable multi-selection; alignment -> compact single selection; notification topics -> nested/hierarchical selection; sample report -> any asynchronously resolved content; release milestones -> any ordered dated sequence; editor/preview -> other resizable workspaces; and profile dialog -> confirmations/forms/settings.

- [ ] **Step 2: Verify no interaction behavior or example code was changed**

Run the focused tests for touched examples and verify the rendered specific sample and code block are still present.

### Task 5: Verify package and documentation behavior

**Files:** all files changed by Tasks 1-4.

- [ ] Run `dotnet build Web.Client/Web.Client.csproj` (or isolate output when Visual Studio locks the default output).
- [ ] Run the focused `beauo.style.Tests` selectors from Tasks 1-4.
- [ ] Run the full `tests/beauo.style.Tests/beauo.style.Tests.csproj` suite and report any failures not caused by this work.
- [ ] Run `git diff --check` for whitespace errors.
