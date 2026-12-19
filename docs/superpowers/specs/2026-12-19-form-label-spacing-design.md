# Form label spacing design

## Intent
Make the gap between a form label and its control consistent and owned by `FormLabel`, rather than incidental to the surrounding `Row`. Keep the existing medium horizontal gap and make legend spacing use the same underlying spacing rule.

## Goals and non-goals
- `FormLabel` applies the gap on the correct side for labels before or after their control.
- Fieldset and button-group legends reuse the spacing partial in the block direction.
- Preserve current visual ordering, alignment, typography, and control behavior.
- Field and Select row containers must not add another gap between label and control.
- Do not redesign form layout or change the shared `Row` component.

## Approaches
1. Put logical inline spacing on `FormLabel`, expose the reversed-control case to it, and share a small Sass spacing mixin with legend styles. Recommended and selected by default because it gives the label ownership while supporting fieldsets/legends that cannot use `FormLabel` directly.
2. Keep spacing on `Row` and standardize the row gap. Simpler, but leaves ownership with the generic layout component.
3. Add separate spacing values to each component. Flexible but duplicates policy and can drift.

## Constraints and implementation calls
- Use the existing medium row gap as the horizontal standard.
- Reversed fields (currently checkbox fields) must put the same gap between the input and label.
- Legends apply the shared gap below the legend; the shared Sass helper should expose direction rather than forcing identical markup or styles.
- Treat the existing uncommitted workspace changes as user work and preserve them.

## Verification
Add focused style/component coverage for both `FormLabel` orientations and legend spacing, then build and run the relevant form/style tests.
