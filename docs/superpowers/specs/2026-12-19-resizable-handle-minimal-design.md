# Resizable handle minimalist treatment

## Intent
Make the resizable-panel divider feel consistent with Beauo's flat, restrained components while keeping its drag and keyboard affordances clear.

## Goals and constraints
- Keep the existing 24px handle hit area and all markup, pointer behavior, ARIA, and keyboard behavior.
- At rest, show only a quiet 1px divider; on hover or keyboard focus, make the divider slightly stronger and use the existing blue foreground token.
- Keep the existing visible keyboard-focus outline.
- Limit production changes to the resizable handle's SCSS; no token, component API, or interaction changes.
- Add a focused test that guards the divider's visual contract.

## Non-goals and anti-goals
Do not add a visible grip, icon, new animation, or heavier border treatment. Do not reduce the handle's usable target area or obscure its separator role.

## Approaches
1. A minimal divider that strengthens on hover/focus (selected): removes the decorative grip but retains a clear interaction signal.
2. A small centered grip over a muted divider: keeps the drag affordance always visible, but preserves more ornament than the surrounding components suggest.

## Decision
The user asked for a more minimalist fit. As the user was unavailable to choose between the two treatments, proceed with the recommended minimal divider, preserving the existing hit target and focus affordance.

## Builder calls
Use the existing `GreyLight` and `Blue` foreground tokens. Keep CSS-only changes in `ResizableHandle.razor.scss`.
