# Square Decorative Corners Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make decorative component and documentation corners rectangular while preserving intentional circular/pill controls.

**Architecture:** Edit existing SCSS sources only and let the Sass build regenerate scoped CSS. Apply the same square-corner direction to the component library and the documentation site.

**Tech Stack:** SCSS, Blazor scoped CSS, .NET build and MSTest.

**Spec:** `docs/superpowers/specs/2026-12-19-square-decorative-corners-design.md`

## Global Constraints

- Preserve intentional circular/pill geometry for switches, progress indicators, and button spinners.
- Preserve interaction, spacing, focus states, and existing colors.
- Do not use a blanket CSS override.

## Review Focus

- Circular controls remain circular: confirm the switch, progress, and spinner CSS keeps its existing pill/50% radii.
- Every decorative rounded surface is squared: search updated SCSS sources and inspect regenerated scoped CSS after build.
- Both light/dark documentation styles and component styles continue to compile: build the affected projects and run the style test project.

---

### Task 1: Square component-library surfaces

**Files:**
- Modify: `beauo.style/Components/Actions/Button.razor.scss`
- Modify: `beauo.style/Components/Actions/Link.razor.scss`
- Modify: `beauo.style/Components/Actions/ToggleButton.razor.scss`
- Modify: `beauo.style/Components/Feedback/ActionLog.razor.scss`
- Modify: `beauo.style/Components/Feedback/Alert.razor.scss`
- Modify: `beauo.style/Components/Feedback/AlertDialog.razor.scss`
- Modify: `beauo.style/Components/Feedback/Dialog.razor.scss`
- Modify: `beauo.style/Components/Feedback/Drawer.razor.scss`
- Modify: `beauo.style/Components/Feedback/ToastItem.razor.scss`
- Modify: `beauo.style/Components/Feedback/Tooltip.razor.scss`
- Modify: `beauo.style/Components/Forms/_control.scss`
- Modify: `beauo.style/Components/Forms/_select-dropdown.scss`
- Modify: `beauo.style/Components/Forms/Fieldset.razor.scss`
- Modify: `beauo.style/Components/Forms/Select.razor.scss`
- Modify: `beauo.style/Components/Layout/PanelGroup.razor.scss`
- Modify: `beauo.style/Components/Layout/_panel.scss`
- Verify: generated scoped CSS and preserved circular-control styles.

- [x] Replace decorative radii with `0`, keeping spinner/circular geometry unchanged.
- [x] Build `beauo.style/beauo.style.csproj` and inspect generated CSS for squared surfaces and retained round controls.

### Task 2: Square documentation surfaces

**Files:**
- Modify: `Web.Client/Styles/app.scss`
- Modify: `Web.Client/Layout/MainLayout.razor.scss`
- Modify: `Web.Client/Components/Documentation/ComponentExample.razor.scss`
- Modify: `Web.Client/Components/Documentation/Sidebar.razor.scss`
- Verify: generated scoped CSS.

- [x] Replace decorative radii with `0` without changing layout or focus styling.
- [x] Build `Web.Client/Web.Client.csproj` in an alternate output folder and run the style test project.

Validation: the full style suite compiled but had five failures in existing documentation/form tests (four recurring and one varying between runs); the 37 relevant component behavior tests passed. The normal client output was locked by the active Visual Studio debug session.
