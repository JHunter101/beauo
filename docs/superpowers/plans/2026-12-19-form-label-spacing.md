# Form Label Spacing Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make `FormLabel` own the consistent label/control gap and let legend outliers reuse its spacing rule.

**Architecture:** Add one Sass partial with logical inline and block spacing mixins. `FormLabel` applies inline spacing according to whether the control precedes it; field and select rows retain centered flex layout without an additional row gap. Fieldset and button-group legends reuse the partial's block spacing.

**Tech Stack:** Blazor Razor components, isolated Sass, MSTest with bUnit.

**Spec:** `docs/superpowers/specs/2026-12-19-form-label-spacing-design.md`

## Global Constraints

- Use the existing medium horizontal gap (`Size12`, equivalent to `GapClass.Medium`).
- Reversed fields must put the same gap between the control and label.
- Legends apply the shared gap below the legend.
- Preserve current visual ordering, alignment, typography, and control behavior.
- Preserve existing uncommitted workspace changes.

## Review Focus

- Control-before-label spacing must remain on the label's leading inline edge in RTL as well as LTR; test the rendered control-before-label modifier.
- Normal labels must retain the trailing inline gap; test the default FormLabel class.
- Removing generic row gaps must preserve centered flex row layout; build the style project and run FormRefactoringTests.
- Fieldset and button-group legends must use block-end spacing from the shared partial; ensure both Sass files compile in the project build.
- Existing FormLabel consumers without Field wrappers must still receive the default gap; cover direct FormLabel rendering in the focused test.

---

### Task 1: FormLabel spacing and legend reuse

**Files:**
- Create: `beauo.style/Components/Forms/_form-label.scss`
- Create: `beauo.style/Components/Forms/FormLabel.razor.scss`
- Modify: `beauo.style/Components/Forms/FormLabel.razor`
- Modify: `beauo.style/Components/Forms/Field.razor`
- Modify: `beauo.style/Components/Forms/Field.razor.scss`
- Modify: `beauo.style/Components/Forms/Select.razor`
- Modify: `beauo.style/Components/Forms/Select.razor.scss`
- Modify: `beauo.style/Components/Forms/Fieldset.razor.scss`
- Modify: `beauo.style/Components/Actions/ButtonGroup.razor.scss`
- Modify: `Web.Client/Pages/ComponentDetails/Forms/FormLabel.razor`
- Modify: `Web.Client/Pages/ComponentDetails/Forms/FormLabel.razor.scss`
- Test: `tests/beauo.style.Tests/FormRefactoringTests.cs`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- `FormLabel` gains `[Parameter] public bool ControlBeforeLabel { get; set; }`.
- `Field` passes `InputFirst` to `FormLabel.ControlBeforeLabel`.
- Sass partial exposes inline-end, inline-start, and block-end spacing mixins using `Size12`.

- [x] **Step 1: Write a failing orientation test**

Add `FormLabelUsesConsistentGapForEitherControlOrder` to `FormRefactoringTests`. Render a plain `FormLabel`, a checkbox, and an `Input`; assert the plain label and `Input` label have only `form-label`, while the checkbox label has both `form-label` and `form-label--control-before`. Add `FormLabelExamplePlacesLabelAndControlInTheSameRow` to `DocumentationSiteTests` and assert the live example places the associated label and input in its horizontal wrapper.

- [x] **Step 2: Run the focused test and confirm it fails**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter FullyQualifiedName~FormLabelUsesConsistentGapForEitherControlOrder`
Expected: FAIL because FormLabel does not yet emit the class or accept the control-order parameter.

- [x] **Step 3: Implement FormLabel and field/select row spacing**

Add the `ControlBeforeLabel` parameter and classes to `FormLabel.razor`. In `Field.razor`, pass `InputFirst` through and replace the generic `Row` with a centered `.row.field-row` flex container that has no gap utility. In `Select.razor`, replace its generic `Row` with a centered `.row.select-row` flex container that has no gap utility. Define those row styles in their isolated Sass files. Add `FormLabel.razor.scss` that applies the shared partial's inline-end gap by default and inline-start gap for `form-label--control-before`. Update the FormLabel component page to document the gap behavior and use a horizontal `.form-label-example` layout so the margin is visible.

- [x] **Step 4: Add shared spacing mixins and reuse them for legends**

Create `_form-label.scss` with inline-end, inline-start, and block-end mixins, each using `tokens.variable("SizeVar", "Size12")`. Include the block-end mixin in the nested fieldset legend styles and the button-group legend styles, replacing their independent bottom-spacing rule.

- [x] **Step 5: Run focused test and project build**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter FullyQualifiedName~FormLabelUsesConsistentGapForEitherControlOrder`
Expected: PASS.
Run: `dotnet build beauo.style/beauo.style.csproj`
Expected: PASS with Sass styles compiled successfully.

- [x] **Step 6: Run related form regression tests**

Run: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj --filter FullyQualifiedName~FormRefactoringTests`
Expected: PASS, including checkbox ordering and select label association coverage. Also run `ValidationAlertTests` and `FormLabelExamplePlacesLabelAndControlInTheSameRow` to verify the retained `.row` hook and the visible horizontal gap example.

Final verification: the focused form, validation, and documentation tests passed (21/21); the rebuilt full style suite passed (213/213).
