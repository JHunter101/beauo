# Button API and dropdown sizing design

## Intent
Simplify `Button` by removing parameters callers can replace with native attributes or derive from the click handler, and make its additional-actions menu content-sized rather than split-button-width. Preserve the native `button` default and keep async pending feedback.

## Goals and non-goals
- Remove `Type`, `IsLoading`, and `AdditionalActionsLabel` as public parameters.
- Allow an unmatched `type` attribute to override the default `button` type.
- Show a private loading state while the primary `OnClick` callback is awaited; always clear it on completion or failure.
- Use a fixed accessible label, “More actions,” and size the menu to its contents within the viewport.
- Update affected tests, documentation, and examples. Do not change unrelated `Dropdown` behavior or package boundaries.

## Approaches
- **Private loading around `OnClick` (selected):** automatically show pending state for async handlers without requiring parent state. This matches the request and keeps failures from leaving the button loading.
- **Retain parent-controlled `IsLoading`:** preserves explicit loading control but retains the parameter the request says is unnecessary.
- **Combine automatic and controlled loading:** supports both but adds API complexity and ambiguous state without a requested use case.

The selected approach also keeps `type="button"` as the default while placing unmatched attributes so an explicit `type="submit"` can override it, fixes the additional-actions label, and removes the split menu's full-parent minimum width. Tests will cover forwarded type, async loading lifecycle, fixed menu label, and existing split-action behavior.

## Constraints and implementation calls
Keep the component's existing async `EventCallback<MouseEventArgs>` API and Blazor conventions. Do not suppress callback exceptions; clear loading in `finally` and let normal Blazor error handling surface failures. The menu may grow to its content width but must remain capped to the viewport.
