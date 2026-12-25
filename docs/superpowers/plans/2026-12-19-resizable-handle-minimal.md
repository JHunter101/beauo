# Resizable Handle Minimalist Treatment Implementation Plan

> **For agentic workers:** Follow the plan task-by-task in the current session.

**Goal:** Make the resizable-panel divider match Beauo's flat, minimalist component styling.

**Architecture:** Keep the existing handle markup, hit area, and interaction behavior. Simplify only the pseudo-element styling in the handle SCSS to a subtle divider that strengthens on hover and keyboard focus.

**Tech Stack:** .NET 11, Blazor, SCSS, Design Tokens.

**Spec:** `docs/superpowers/specs/2026-12-19-resizable-handle-minimal-design.md`

## Global Constraints

- Keep the 24px handle hit area and all existing ARIA, pointer, and keyboard behavior.
- Limit production changes to `beauo.style/Components/Layout/ResizableHandle.razor.scss`; add only the focused stylesheet regression test.
- Use existing `GreyLight` and `Blue` foreground tokens; do not introduce a grip, icon, or animation.

## Review Focus

- Horizontal and vertical handles must both center their divider and show the stronger state on hover/focus.
- Keyboard focus must retain its visible outline.
- The 24px target and component behavior must remain unchanged.

---

### Task 1: Refine resizable handle appearance

**Files:**
- Test: `tests/beauo.style.Tests/resizable-handle-style.test.mjs`
- Modify: `beauo.style/Components/Layout/ResizableHandle.razor.scss`

**Interfaces:**
- Consumes: Existing `.resizable-handle` classes `vertical` and `horizontal` and existing `GreyLight` and `Blue` foreground tokens.
- Produces: A quiet 1px separator at rest, slightly stronger in blue on hover or keyboard focus; existing handle semantics and 24px hit area remain untouched.

- [x] **Step 1: Write a failing stylesheet contract test**

Assert that the source has a 24px hit area, no decorative `::after` grip, centered 1px divider rules for both orientations, a blue 2px hover/focus state, and the existing focus outline.

- [x] **Step 2: Run the test to verify it fails**

Run: `node --test tests/beauo.style.Tests/resizable-handle-style.test.mjs`
Expected: FAIL because the current stylesheet still contains the grip and lacks the specified minimal divider states.

- [x] **Step 3: Replace the bordered grip with a single quiet divider**

Remove the `::after` grip styling. Center the `::before` divider across the 24px handle area, use the `GreyLight` foreground token at rest, and strengthen it to 2px in the `Blue` foreground token on `:hover` and `:focus-visible`. Keep horizontal and vertical variants oriented correctly and retain the current focus outline.

- [x] **Step 4: Run the stylesheet test and build the style project**

Run: `node --test tests/beauo.style.Tests/resizable-handle-style.test.mjs` and `dotnet build beauo.style/beauo.style.csproj`
Expected: The test passes and the build succeeds with SCSS compilation complete.

- [x] **Step 5: Review generated CSS and the diff**

Confirm generated handle styles contain only the centered divider treatment, both directions, the hover/focus state, and the unchanged focus outline. Confirm no component markup, interaction, or unrelated files changed.
