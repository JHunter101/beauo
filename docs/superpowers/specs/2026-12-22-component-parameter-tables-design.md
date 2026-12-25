# Per-Component Parameter Tables and Example Links

## Intent

Make each component API independently scannable while keeping related component demos together where they already share a route. A parameter's example link must lead to an example that actually demonstrates that parameter's behavior.

## Goals

- Render one parameter table per component, including on routes that document related components.
- Place each table in an independently collapsible accordion, expanded initially.
- Place each component's GitHub source link beside its accordion title, available even when collapsed.
- Keep component-group routes and live examples together; family pages remain category indexes.
- Show a parameter-level example link only when a curated example demonstrates that parameter's behavior.
- Leave the example cell without a link when no current example demonstrates the parameter; do not imply coverage from component membership alone.
- Preserve accessible table semantics, base-relative links, working examples, and existing routes.

## Non-goals

- Create a separate route for every child in an existing component group.
- Add or rewrite demos solely to make every parameter linkable.
- Treat a component demo as coverage for every parameter by default.

## Approaches

1. **Separate tables on existing component-group routes (chosen).** Keeps related demos together while making each component's parameter list distinct. Maintain an explicit parameter-to-example mapping; render no link for unmapped parameters.
2. **Separate route for every component.** Gives each API a dedicated page but duplicates or relocates existing composite examples and expands routing changes unnecessarily.
3. **One group table with component sections.** Preserves current compact layout but does not satisfy the request for a table per component.

## Constraints and behavior

- Keep current component-group route structure and composite groupings.
- Use DataTable for family indexes and one semantic DataTable for each component represented by the group page. Each parameter table lists that component's public `[Parameter]` properties, descriptions, and example cells.
- Disable alternating row backgrounds for parameter tables, while keeping DataTable striped by default elsewhere.
- Supply a visually hidden DataTable caption to retain an accessible table name without duplicating the accordion title.
- Example availability is curated per component parameter. A demo may be linked only when it visibly or behaviorally exercises the parameter; a matching component name or a valid anchor alone is insufficient.
- If a parameter is not demonstrated by an existing example, show an explicit no-example marker rather than a misleading link.
- Keep the generic parameter coverage test and add assertions for table separation, known demonstrated parameters, and parameters without a matching example.
- Keep unrelated existing working-tree changes intact.

## Implementation calls left to the builder

Choose the smallest clear representation for absent examples and for the explicit parameter-to-example metadata, following existing UI conventions. Preserve existing base-relative URL behavior and verify all current component tests.
