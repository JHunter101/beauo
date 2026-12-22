# Button API and dropdown sizing Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Simplify Button's public API, derive loading feedback from awaited primary clicks, and let its additional-actions menu fit its content.

**Architecture:** Keep `OnClick` as `EventCallback<MouseEventArgs>`, wrap it in a private async handler, and preserve native `type="button"` while allowing unmatched attributes to override it. Fix the additional-actions accessible name and override shared full-width menu sizing only for this split button.

**Tech Stack:** .NET 11, Blazor, MSTest/bUnit, Sass.

**Spec:** `docs/superpowers/specs/2026-12-23-button-api-design.md`

## Global Constraints

- Keep framework-independent code out of `beauo.style/` changes.
- Keep the Button native type default as `button`; unmatched `type="submit"` can override it.
- Use fixed accessible label `More actions`.
- Clear private loading state on both successful and failed callbacks; do not swallow exceptions.
- Cap the additional-actions menu width to the viewport without forcing it to the split-button width.
- Update related tests, docs, and demo; do not alter unrelated Dropdown behavior.

## Review Focus

- Forwarded type must override the default without allowing user attributes to replace managed click/disabled behavior; test `type="submit"` and the default `button` type.
- Loading must be visible while an incomplete callback is pending and clear when it finishes; test with a `TaskCompletionSource`.
- A failed callback must propagate to Blazor's renderer; production code resets the private flag in `finally`. The renderer is faulted for that event, so the test asserts the reported exception rather than attempting an invalid post-error rerender.
- A canceled callback must clear visible loading state despite Blazor skipping canceled-event completion renders; test that the spinner disappears and both split controls are enabled.
- A missing callback must not leave a button permanently loading; render/click without a delegate and assert no loading marker.
- Additional actions must retain their fixed accessible label and existing close/disable behavior; assert `More actions` in the split-button test.

---

### Task 1: Simplify Button behavior and update its public examples

**Files:**
- Modify: `beauo.style/Components/Actions/Button/Button.razor`
- Modify: `beauo.style/Components/Actions/Button/Button.razor.scss`
- Test: `tests/beauo.style.Tests/ButtonTests.cs`
- Modify: `beauo.style/README.md`
- Modify: `Web.Client/Components/Documentation/ComponentParameterDocumentation.cs`
- Modify: `Web.Client/Pages/ComponentDetails/Actions/Button.razor`
- Modify: `Web.Client/Pages/ComponentDetails/Forms/Input.razor`

**Interfaces:**
- Consumes: Existing `Button.OnClick` (`EventCallback<MouseEventArgs>`), `AdditionalAttributes`, and `AdditionalActions` APIs.
- Produces: No public `Type`, `IsLoading`, or `AdditionalActionsLabel` parameters. The primary native button defaults to `type="button"`, accepts an unmatched type override, and internally shows loading while its click callback is awaited. Additional-actions toggle and group use the fixed accessible label `More actions`.

- [x] **Step 1: Add focused regression tests**

Add or adapt tests in `ButtonTests` to assert default `type="button"`, forwarded `type="submit"`, loading while an incomplete callback is pending and after completion, callback failure reaching the renderer, no loading when no callback exists, and the fixed accessible label. Keep existing split-action, disabled, and close behavior assertions.

- [x] **Step 2: Run the targeted tests and confirm the new behavior fails**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~ButtonTests"`
Expected: FAIL because the old parameters and behavior do not satisfy the added assertions.

- [x] **Step 3: Implement the component changes**

Remove the three public parameters. Place the unmatched-attribute splat after a literal `type="button"` but before managed class, click, and disabled attributes so callers can override type without taking over component-managed behavior. Handle clicks with a private async method that sets a private loading field before awaiting `OnClick.InvokeAsync` and clears it in `finally`. Use that state for spinner, `disabled`, `aria-busy`, and dropdown disable/close logic. Hard-code `More actions` for the toggle and panel accessible labels.

- [x] **Step 4: Make the split menu content-sized**

Remove the split-button panel's `min-width: 100%` constraint and set intrinsic content width with a zero minimum width, retaining the existing viewport maximum. Keep action items full-width within the menu.

- [x] **Step 5: Update docs and examples**

Document loading as automatic during awaited `OnClick`, remove references to `Type`, `IsLoading`, and `AdditionalActionsLabel` as Button parameters, and show `type="submit"` as an unmatched attribute in the form example. Update the Button demo to use an async callback that stays pending briefly instead of setting loading directly. Remove stale parameter-description/example mappings for removed parameters and document the fixed additional-actions label.

- [x] **Step 6: Run targeted tests, then build the solution**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~ButtonTests"`
Expected: PASS.

Run: `dotnet build beauo.slnx`
Expected: Build succeeds with no errors, including the demo and updated component docs.
