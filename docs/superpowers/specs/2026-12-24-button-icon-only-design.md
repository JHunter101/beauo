# Button Icon-Only Variant Design

## Intent
Add a compact icon-only variant of `Button` for actions that should take less visual space while retaining an accessible name.

## Design
Add an `IconOnly` boolean parameter, defaulting to `false`. In icon-only mode, keep the required `Text` parameter as the button's `aria-label`, visually hide its rendered text, and show the existing `Icon` (or spinner while loading). Apply compact, square-oriented padding to the primary button and its split-button action toggle. Existing buttons retain their current rendering and sizing.

## Approaches
- **Chosen: use `Text` as the accessible name.** Reuses the existing required label, avoids duplicate API state, and keeps the icon-only control accessible.
- **Separate accessible-label parameter.** Adds an extra required concept despite `Text` already being mandatory.
- **Caller-managed markup/classes.** Does not provide a built-in variant or consistent sizing/accessibility behavior.

## Constraints and non-goals
Keep the component change within `beauo.style`; preserve framework-independent package boundaries and existing button behavior when `IconOnly` is false. Do not change click/loading/split-action semantics or add dependencies. Update the button's example and its parameter-description catalog entry, and add focused bUnit coverage for icon-only rendering and accessible naming.

## Builder decisions
Use a visually-hidden text span rather than removing the label from the DOM. Keep the existing `Icon` parameter for the visual icon and use the existing typed size class behavior without changing design tokens.
