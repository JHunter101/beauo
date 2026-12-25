# Shared dropdown Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Extract shared dropdown interaction into `Beauo.Components.Dropdown` and reuse it in Select, MultiSelect, Button additional actions, and the documentation header.

**Architecture:** Add a controlled Blazor component that renders a customizable button trigger, outside-click backdrop, and arbitrary panel content. It owns toggling, Escape/backdrop dismissal, and trigger focus restoration; consumers retain selection, filtering, and content-specific state. DataTable column filters use MultiSelect already and will inherit the shared component without a separate production-code change.

**Tech Stack:** .NET 11, Blazor, bUnit, MSTest, Sass.

**Spec:** `docs/superpowers/specs/2026-12-22-shared-dropdown-design.md`

## Global Constraints

- Do not change Select/MultiSelect public APIs or DataTable filtering semantics.
- Do not add a framework dependency or put Blazor-specific code in the framework-independent core package.
- Do not change the header's existing theme toggle behavior or remove the release-history destination.

## Review Focus

- Closing via backdrop or Escape must update `aria-expanded` and remove the panel; covered by `DropdownTests.OutsideClickAndEscapeCloseThePanel`.
- Escape dismissal must restore focus to the trigger; covered by `DropdownTests.EscapeRestoresFocusToTheTrigger`.
- A disabled trigger must not open the panel; covered by `DropdownTests.DisabledDropdownCannotBeOpened`.
- Select/MultiSelect search focus, filtering, disabled-state cleanup, and value behavior must survive migration; covered by existing `SelectTests` and `MultiSelectTests`.
- Button action dismissal and DataTable column filtering must remain intact through composition; covered by existing `ButtonTests` and `DataTableTests`.

---

### Task 1: Add shared Dropdown primitive

**Files:**
- Create: `beauo.style/Components/Actions/Dropdown/Dropdown.razor`
- Create: `beauo.style/Components/Actions/Dropdown/Dropdown.razor.scss`
- Test: `tests/beauo.style.Tests/DropdownTests.cs`

**Interfaces:**
- Produces `Dropdown` in namespace `Beauo.Components` with trigger and panel fragments, accessible labels/roles, customizable classes, controlled `IsOpen`/`IsOpenChanged`, and optional unmatched HTML attributes applied to the trigger. `BackdropLabel` defaults to `Close options`; `CloseOnContentClick` is opt-in.
- Renders the shared panel only while open, closes through the backdrop or Escape, and restores focus to the trigger when the open-to-closed transition completes.

- [x] **Step 1: Write failing component tests** named `OutsideClickAndEscapeCloseThePanel`, `EscapeRestoresFocusToTheTrigger`, and `DisabledDropdownCannotBeOpened`. Assert trigger expanded/control attributes, panel presence, callback state, disabled behavior, and focus invocation.
- [x] **Step 2: Run the focused tests**; the missing-component failure was observed as expected.
- [x] **Step 3: Implement Dropdown** with configurable trigger/panel markup and shared controlled open/close behavior.
- [x] **Step 4: Run the focused tests**; all 3 Dropdown tests pass.

### Task 2: Migrate Select and MultiSelect

**Files:**
- Modify: `beauo.style/Components/Forms/Select/Select.razor`
- Modify: `beauo.style/Components/Forms/Select/Select.razor.scss`
- Modify: `beauo.style/Components/Forms/MultiSelect/MultiSelect.razor`
- Modify: `beauo.style/Components/Forms/MultiSelect/MultiSelect.razor.scss`
- Existing tests: `tests/beauo.style.Tests/SelectTests.cs`, `tests/beauo.style.Tests/MultiSelectTests.cs`, `tests/beauo.style.Tests/DataTableTests.cs`

**Interfaces:**
- Consumes the `Dropdown` API from Task 1. Select and MultiSelect keep their current public parameters and internal filtering/selection logic; DataTable filters inherit the behavior through MultiSelect.

- [x] **Step 1: Refactor Select and MultiSelect** to provide their trigger/panel content to Dropdown, wiring open-state changes to existing search reset and focus behavior.
- [x] **Step 2: Run the focused regression tests**; the isolated harness passed Select, MultiSelect, and DataTable coverage.

### Task 3: Migrate Button additional actions

**Files:**
- Modify: `beauo.style/Components/Actions/Button/Button.razor`
- Modify: `beauo.style/Components/Actions/Button/Button.razor.scss`
- Modify: `tests/beauo.style.Tests/ButtonTests.cs`

**Interfaces:**
- Consumes the `Dropdown` API from Task 1. Button's primary action remains independent; action selection closes the panel, and unmatched trigger attributes preserve the destructive state marker.

- [x] **Step 1: Replace Button's local popup state/backdrop/Escape logic** with Dropdown while preserving the split-button markup and styling classes.
- [x] **Step 2: Run the focused regression tests**; all Button tests pass as part of the 47-test focused run.

### Task 4: Use Dropdown for documentation header controls

**Files:**
- Modify: `Web.Client/Layout/MainLayout.razor`
- Modify: `Web.Client/Layout/MainLayout.razor.scss`
- Modify: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes the controlled `Dropdown` API. The settings panel hosts the existing theme `Switch`; the release-info panel contains the current release-history link. Each header popup keeps independent open state.

- [x] **Step 1: Replace the hand-built `<details>` settings popup** with Dropdown and keep the existing `_darkTheme` binding.
- [x] **Step 2: Convert the release-history icon into a Dropdown trigger** and keep the existing release-history link reachable in its panel.
- [x] **Step 3: Build the demo project** with `dotnet build Web.Client/Web.Client.csproj -c Release`; successful with 0 warnings and 0 errors.

### Task 5: Verify the integrated change

**Files:**
- Verify: `tests/beauo.style.Tests/beauo.style.Tests.csproj`
- Verify: `Web.Client/Web.Client.csproj`

- [x] **Step 1: Run the focused regression set** for Dropdown, Button, Select, MultiSelect, DataTable, and both header controls; 47 passed, 0 failed.
- [x] **Step 2: Run the full style/component test project**; 276 passed and 19 documentation-page/content tests failed outside the changed Dropdown callsites.
- [x] **Step 3: Build the demo project**; successful with 0 warnings and 0 errors.
