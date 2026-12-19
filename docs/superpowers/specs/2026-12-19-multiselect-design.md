# MultiSelect Design

## Intent
Add a searchable multi-value form control for option sets too large for the existing always-visible `CheckboxGroup`.

## Goals and constraints
- Provide `Values`/`ValuesChanged` with `HashSet<TValue>` to match `CheckboxGroup` binding and preserve the caller's comparer when toggling.
- Filter options case-insensitively as the user types; filtering must not remove selected values.
- Support custom option rendering, optional search text, disabled control state, and per-option disabling.
- Keep the established Beauo form styling and add a documented example and navigation entry.

## Non-goals
A popup combobox, selected-value chips, native `<select multiple>`, max-selection rules, or a replacement for `CheckboxGroup`.

## Approaches
- Searchable checklist: always-visible search input and checkboxes. Chosen because it reuses existing checkbox behavior and binding while allowing large option sets to be narrowed.
- Native `<select multiple>`: native but selection and keyboard UX are less discoverable, and it does not reuse existing option rendering.
- Popup combobox: compact, but introduces custom popup, focus, keyboard, and dismissal behavior outside this request.

## Implementation calls
Use the generic `MultiSelect<TValue>` component in `Beauo.Components.Settings` with `Values`, `ValuesChanged`, `Label`, `Options`, `IsDisabled`, `IsOptionDisabled`, `SearchTextSelector`, and `ChildContent`. Render filtered options through the existing `Checkbox` component. Add a `MultiSelect` documentation route and live example demonstrating initial selection, search, update, and reset.

`DataTable` already supports row multiselection through `SelectionMode.Multiple`, `SelectedItems`, and `SelectedItemsChanged`, including select-all. Leave that independent API unchanged: the table selects rows (`TItem`), while `MultiSelect` selects options (`TValue`), and there is no shared UI or state contract that merits a new abstraction.
