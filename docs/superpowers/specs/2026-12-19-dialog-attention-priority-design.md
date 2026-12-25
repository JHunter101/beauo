# Dialog attention-priority design

## Intent and scope
Allow the reusable `Dialog` to indicate priority of attention without presenting a close icon. The default dialog remains unchanged, and the specialized `AlertDialog` remains unchanged.

## Goals and constraints
- Add an opt-in `PriorityOfAttention` parameter, defaulting to `false`.
- When enabled, render `role="alertdialog"` and omit the close-icon button.
- Preserve the existing `role="dialog"`, close button, and close callbacks when disabled.
- Keep Escape/native-close behavior and the current component API otherwise unchanged.
- Follow existing Blazor component and MSTest/bUnit patterns.

## Approaches
- **Only keep the specialized `AlertDialog`:** no implementation needed there, but it does not let callers use flexible `Dialog` content with priority semantics.
- **Add an opt-in priority mode to `Dialog` (selected):** minimal additive API, with the role and icon changing together; default behavior remains compatible.
- **Replace or merge `AlertDialog` into `Dialog`:** unnecessary API and behavior churn for this request.

## Builder calls
Add a boolean `PriorityOfAttention` parameter to `Dialog`; use it to switch the dialog role and conditionally render the close icon. Add bUnit coverage for both priority states and preserve the existing default-dialog close test.
