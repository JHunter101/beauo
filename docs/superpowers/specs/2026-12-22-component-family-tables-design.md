# Per-Component Parameter Tables

> Superseded by [Per-Component Parameter Tables and Example Links](2026-12-22-component-parameter-tables-design.md), which clarifies separate tables per component and links only to examples that demonstrate the parameter.

## Intent

Make component documentation easier to scan by giving each component or related component group its own page. Each page presents a parameter table with descriptions and links to live examples on that same page.

## Goals

- Keep family pages as category indexes linking to component or related-group documentation pages.
- Render a semantic parameter table on each component/group page with component, parameter, description, and example columns.
- Link each parameter row to the corresponding live example on the same page.
- Preserve existing rendered markup, source examples, and interactions in the group pages.
- Keep related components together where an existing example demonstrates them as a unit, such as Checkbox, CheckboxGroup, and Field.
- Do not expose absorbed child components as separate documentation routes; document them through their parent group's table and example.
- Keep unique cross-component demos such as the feedback showcase available.

## Non-goals

- Redesign component examples or embed interactive previews inside parameter table rows.
- Change the styling/token page or unrelated documentation pages.
- Add redirects for absorbed child routes.

## Constraints

- Use the existing Blazor documentation components, `ComponentNavigation` metadata, and group page catalog.
- Discover public `[Parameter]` properties and provide a clear description for each.
- Preserve semantic/accessibility patterns and base-path-safe navigation links.
- Preserve unrelated working-tree changes. Keep Field represented through the Checkbox example, but do not expose a standalone Field route.

## Approaches considered

1. **Per-component/group parameter pages (chosen).** Each page describes the component API and links directly to its live examples; family pages remain indexes.
2. **Family-wide parameter tables.** Compact, but mixes unrelated components and makes the parameter surface hard to scan.
3. **Embed a live preview in every parameter row.** Duplicates examples, enlarges tables, and complicates interactive rows.

The chosen approach keeps each example's implementation and source in one place while ensuring parameter links land on its live example. Family indexes use the same component/group metadata as the sidebar; component/group pages use a separate parameter catalog to map public API parameters to descriptions and example anchors.

## Page behavior

- Family pages link to each component/group documentation page and do not embed all family demos.
- A component/group page renders its parameter table before the group's live examples.
- Parameter links are base-relative and target a live example anchor on the same page.
- Grouped components link to the most specific live example available on their group page, including inline member examples.
- A component with no public parameters receives an explicit “None” row and an example link.
- Absorbed child routes, including Field, remain unavailable as standalone routes.
- Verify family navigation, group composition, parameter coverage/descriptions, same-page anchors, source display, and interactions in documentation tests.
