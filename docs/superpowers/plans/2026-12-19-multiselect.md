# MultiSelect Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a searchable, generic multi-value checklist component and document it in the component guide.

**Architecture:** `MultiSelect<TValue>` renders a search field and filtered `Checkbox` options, matching the existing `CheckboxGroup` API and preserving the supplied `HashSet<TValue>` comparer. A dedicated component page and navigation entry demonstrate binding, filtering, and resetting selections.

**Tech Stack:** Blazor Razor components, C#, Sass, MSTest, bUnit.

**Spec:** `docs/superpowers/specs/2026-12-19-multiselect-design.md`

## Global Constraints

- Provide `Values`/`ValuesChanged` with `HashSet<TValue>` to match `CheckboxGroup` binding and preserve the caller's comparer when toggling.
- Filter options case-insensitively as the user types; filtering must not remove selected values.
- Support custom option rendering, optional search text, disabled control state, and per-option disabling.
- Keep the established Beauo form styling and add a documented example and navigation entry.
- A popup combobox, selected-value chips, native `<select multiple>`, max-selection rules, or a replacement for `CheckboxGroup` are non-goals.

## Review Focus

- Filtering hides selected options: their values must remain selected and become visible again when the query clears; test filtering and clearing with a preselected option.
- A custom `HashSet<TValue>` comparer must survive toggles; test case-insensitive values remain consistent.
- Custom display text can differ from `ToString()`; test `SearchTextSelector` filters the rendered child label.
- Globally disabled and individually disabled options must not change values; test both disabled cases.
- Empty option lists and queries with no matches must produce an accessible no-results state without losing selections; test the no-match output and query reset.

---

### Task 1: Searchable MultiSelect and documentation

**Files:**
- Create: `beauo.style/Components/Forms/MultiSelect.razor`
- Create: `beauo.style/Components/Forms/MultiSelect.razor.scss`
- Create: `tests/beauo.style.Tests/MultiSelectTests.cs`
- Create: `Web.Client/Pages/ComponentDetails/Forms/MultiSelect.razor`
- Modify: `Web.Client/Components/Documentation/ComponentNavigation.cs`
- Modify: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes: `Checkbox` (`Value`, `ValueChanged`, `IsDisabled`, and `ChildContent`); existing `CheckboxGroup` pattern.
- Produces: `MultiSelect<TValue>` parameters `HashSet<TValue> Values`, `EventCallback<HashSet<TValue>> ValuesChanged`, `string Label`, `IEnumerable<TValue> Options`, `bool IsDisabled`, `Func<TValue, bool>? IsOptionDisabled`, `Func<TValue, string>? SearchTextSelector`, and `RenderFragment<TValue>? ChildContent`.

- [ ] **Step 1: Write failing bUnit tests** in `MultiSelectTests.cs` for `SearchFiltersOptionsAndPreservesSelectedValues`, `ToggleOptionEmitsComparerPreservingHashSet`, `SearchUsesCustomOptionText`, `DisabledOptionsCannotBeToggled`, and `NoMatchesAreReportedAccessibly`. Assert rendered checkbox labels/checked states and emitted `ValuesChanged` values.
- [ ] **Step 2: Run the targeted tests and confirm they fail** because `MultiSelect<TValue>` does not exist.

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj --no-restore --filter FullyQualifiedName~MultiSelectTests`
Expected: FAIL at compile time due to missing `MultiSelect` component.

- [ ] **Step 3: Implement `MultiSelect<TValue>`** with case-insensitive filtering, comparer-preserving cloned sets on toggles, filtered checkboxes, accessible search/no-results text, custom option rendering/search text, and global/per-option disabled handling. Style it using existing form tokens.
- [ ] **Step 4: Run targeted component tests** and confirm all `MultiSelectTests` pass.

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj --no-restore --filter FullyQualifiedName~MultiSelectTests`
Expected: all five tests pass.

- [ ] **Step 5: Add a documentation page and navigation item** demonstrating a preselected value, searching, live selected-value status, and reset to a default set; update the catalog count and assert the new route in `DocumentationSiteTests.cs`.
- [ ] **Step 6: Run the full style test project and build the documentation app**.

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj --no-restore`
Expected: all tests pass.

Run: `dotnet build Web.Client\Web.Client.csproj --no-restore`
Expected: build succeeds.
