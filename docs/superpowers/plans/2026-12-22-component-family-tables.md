# Per-Component Parameter Tables Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Render a separate parameter table for every component and only link a parameter to an example that demonstrates its behavior.

**Architecture:** Keep existing component-group routes and live examples. Split each route's parameter rows by component into separate semantic tables, and use explicit component/parameter-to-example metadata rather than assuming any group example covers every parameter. Render a clear non-link marker for parameters without a matching demonstration.

**Tech Stack:** .NET 11, Blazor WebAssembly/Razor, SCSS, MSTest and bUnit.

**Spec:** `docs/superpowers/specs/2026-12-22-component-parameter-tables-design.md`

## Global Constraints

- Keep related components on their existing group routes; do not create new child routes.
- Render one parameter table per component, listing every public `[Parameter]` and its description.
- Only link when a curated example actually demonstrates the parameter's behavior; otherwise show `No example available` without an anchor.
- Keep base-relative URLs, accessible tables, existing live examples, and current interactions.
- Preserve unrelated working-tree changes; do not stage or commit changes.

## Review Focus

- A component's table must not contain another component's parameters; pin table separation and exact row membership in Task 1.
- A parameter with no relevant demonstration must not have a link, even when the group has other demos; pin this with `FieldParametersLinkToAnExampleThatShowsItsUsage` and an unmapped-parameter assertion in Task 2.
- Every example link must target a live anchor on the current group route and represent an explicit mapping; verify all rendered links against the page catalog in Task 2.
- Case-insensitive group routes must keep the canonical route and valid links; retain `ComponentGroupRouteLookupIsCaseInsensitive` in Task 2.
- Every table must continue covering the component's public `[Parameter]` properties, including inherited parameters and zero-parameter components; retain reflection coverage in Task 1.

---

### Task 1: Split each group's parameters into component-specific tables

**Files:**
- Modify: `Web.Client/Pages/ComponentGroupPage.razor`
- Modify: `Web.Client/Components/Documentation/ComponentParameterTable.razor`
- Modify: `tests/beauo.style.Tests/ComponentParameterDocumentationTests.cs`

**Interfaces:**
- Consumes: `ComponentParameterPage.Parameters` containing `ComponentName`, `Name`, `Description`, and nullable `ExampleHref`.
- Produces: one `ComponentParameterTable` per distinct component name; each table receives that component's rows and renders a single-component heading/caption.

- [ ] **Step 1: Add a failing test for separate tables**

Update `CheckboxGroupPageDocumentsParametersAndLinksToExamples` to assert exactly three parameter tables on the Checkbox group page (Checkbox, CheckboxGroup, and Field), each table contains rows for only one `data-component`, and its caption names that component. Update the all-groups test to assert table component names are unique per page and the existing reflection coverage still matches each component's public parameters.

- [ ] **Step 2: Run the focused test and verify it fails**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --no-restore --filter "FullyQualifiedName~ComponentParameterDocumentationTests"`
Expected: the checkbox page currently renders one combined table, so the separate-table assertion fails.

- [ ] **Step 3: Render one table per component**

In `ComponentGroupPage.razor`, group parameter rows by `ComponentName` and render one table for each group. In `ComponentParameterTable.razor`, make the caption and table heading identify the single component; keep the existing semantic column headers and scrollable wrapper.

- [ ] **Step 4: Run focused parameter tests**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --no-restore --filter "FullyQualifiedName~ComponentParameterDocumentationTests"`
Expected: separate tables render, and the reflection test still confirms complete parameter coverage.

### Task 2: Link examples only for demonstrated parameter behavior

**Files:**
- Modify: `Web.Client/Components/Documentation/ComponentParameterDocumentation.cs`
- Modify: `Web.Client/Components/Documentation/ComponentParameterTable.razor`
- Modify: relevant `Web.Client/Pages/ComponentDetails/**/*.razor` examples only when a necessary live demonstration is missing and directly required by existing docs
- Modify: `tests/beauo.style.Tests/ComponentParameterDocumentationTests.cs`
- Modify: `tests/beauo.style.Tests/FieldDocumentationTests.cs`

**Interfaces:**
- Consumes: the per-component table rendering from Task 1 and existing `ComponentExamplePageCatalog` entries.
- Produces: nullable `ComponentParameterDocumentation.ExampleHref` backed by explicit component/parameter-to-example metadata. Null means render `No example available` as text, never an anchor.

- [ ] **Step 1: Add a failing test for relevant and absent examples**

Update `FieldParametersLinkToAnExampleThatShowsItsUsage` to assert each Field row links to `components/forms/checkbox#field-example` and that the source shown in that example uses Field's `For`, `Label`, and `InputFirst`. Add an assertion for a component parameter with no demonstrated example: its cell reads `No example available` and contains no anchor. In the all-groups test, require every rendered anchor to point to a live example id on the current canonical route.

- [ ] **Step 2: Run focused tests and verify the link rules fail**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --no-restore --filter "FullyQualifiedName~ComponentParameterDocumentationTests|FullyQualifiedName~FieldDocumentationTests"`
Expected: current metadata incorrectly provides links for all parameters, including parameters whose examples do not demonstrate them.

- [ ] **Step 3: Add explicit example coverage metadata**

Replace the unconditional example href in `ParameterRowsFor` with a curated lookup keyed by component name and parameter name. Populate an entry only after checking the named example's actual markup and behavior. Use the group route and that example's real `DemoId` for matching rows; leave non-matching parameters null. Do not infer coverage from a shared route, component membership, or matching words alone.

- [ ] **Step 4: Render links or the no-example text**

In `ComponentParameterTable.razor`, render a `NavLink` only when `ExampleHref` is non-null; otherwise render the exact text `No example available`. Keep links base-relative and point them to unique live examples on the same component-group page.

- [ ] **Step 5: Run focused coverage and documentation tests**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --no-restore --filter "FullyQualifiedName~ComponentParameterDocumentationTests|FullyQualifiedName~FieldDocumentationTests"`
Expected: each linked parameter is backed by explicit example metadata, Field links to its own example, unmapped parameters have no links, and route casing remains supported.

### Task 3: Verify documentation integration

**Files:**
- Test: `tests/beauo.style.Tests/beauo.style.Tests.csproj`
- Build: `Web.Client/Web.Client.csproj`
- Documentation: `docs/superpowers/specs/2026-12-22-component-parameter-tables-design.md`

**Interfaces:**
- Consumes: component-specific tables and explicit example coverage metadata from Tasks 1 and 2.
- Produces: verified, documented behavior for all component-group pages.

- [ ] **Step 1: Run the complete style test suite**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --no-restore`
Expected: all tests pass, including existing documentation, component, navigation, and interaction tests.

- [ ] **Step 2: Build the demo site**

Run: `dotnet build Web.Client/Web.Client.csproj --no-restore`
Expected: build succeeds with zero warnings and zero errors.

- [ ] **Step 3: Review the implementation and documentation diff**

Confirm the spec and implementation match: one table per component; links only for explicitly verified behavior; no link for uncovered parameters; existing group routes and demos preserved. Do not alter unrelated worktree changes or commit/stage files.
