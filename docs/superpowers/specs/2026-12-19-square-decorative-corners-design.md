# Square Decorative Corners

## Intent
Make components and documentation surfaces rectangular where rounded corners are decorative and visually weaken the design.

## Goals
- Remove ornamental corner radii from component, form, feedback, layout, and docs styles.
- Keep intentional circular/pill geometry for functional shapes, including switches, progress indicators, and button spinners.
- Preserve interaction, spacing, focus states, and existing colors.

## Non-goals
- Redesign component layouts or alter component behavior.
- Remove radii that communicate a meaningful circular/pill shape.

## Approaches
- A global CSS override is quick but also flattens intentional round controls.
- Update the existing SCSS component sources and retain meaningful circles/pills. This is the chosen approach because it is targeted and flows through the existing Sass build.

## Constraints and builder calls
- Treat SCSS as the source of truth; let the normal Sass build refresh scoped CSS.
- Include both the component library and its documentation UI so the visual language stays consistent.
- Retain 50%/pill shapes used by switches, progress indicators, and button spinners; square all other decorative radii.
