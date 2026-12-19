# Dialog Attention Priority Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add an opt-in attention-priority mode to `Dialog` that uses the alert-dialog role and omits the close icon.

**Architecture:** Keep `Dialog` as the flexible component and add a boolean parameter defaulting to false. Bind both semantic role and close-icon rendering to that parameter; leave the specialized `AlertDialog` and all existing close-state handling unchanged.

**Tech Stack:** .NET 11, Blazor, MSTest, bUnit.

**Spec:** `docs/superpowers/specs/2026-12-19-dialog-attention-priority-design.md`

## Global Constraints

- Preserve existing default dialog behavior and its close callbacks.
- Keep Escape/native-close behavior unchanged.
- Do not alter the specialized `AlertDialog`.

## Review Focus

- Default priority must remain false, keeping `role="dialog"` and the close icon; the existing test verifies the close interaction.
- Attention priority must produce `role="alertdialog"` and no close-icon button; the new focused test verifies both outputs.

---

### Task 1: Add Dialog attention-priority mode

**Files:**
- Modify: `beauo.style/Components/Feedback/Dialog.razor`
- Test: `tests/beauo.style.Tests/DialogTests.cs`

**Interfaces:**
- Consumes: Existing `Dialog` parameters and markup.
- Produces: `[Parameter] public bool PriorityOfAttention { get; set; }`, default `false`.

- [x] **Step 1: Add the regression test**

Add `DialogPriorityOfAttentionUsesAlertDialogRoleAndOmitsCloseButton` to `DialogTests`. Render `Dialog` with `PriorityOfAttention = true`; assert the `<dialog>` role is `alertdialog` and that no `button.dialog-close` is rendered. Also assert the existing default-dialog test still sees `role="dialog"` and the close button.

- [x] **Step 2: Run the focused test and confirm it fails**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~DialogTests"`
Expected: FAIL because `Dialog` does not yet expose `PriorityOfAttention`.

- [x] **Step 3: Implement the parameter in `Dialog.razor`**

Add `PriorityOfAttention` defaulting to `false`; render `role="alertdialog"` when true and `role="dialog"` otherwise; render the existing close button only when false. Do not change close event handlers.

- [x] **Step 4: Run the focused tests**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter "FullyQualifiedName~DialogTests"`
Expected: PASS for priority mode and existing default dialog behavior.
