# Beauo component reference navigation design

## Intent

Make every Beauo component independently discoverable and linkable while preserving the grouped catalog experience. The reference serves library users learning APIs and provides stable route boundaries for future automated browser checks.

## Goals

- Give each public Razor component its own documentation route and page.
- Group component links by family in the persistent left navigation, following the information architecture of the supplied shadcn component reference.
- Keep related variants/examples together on each component page with a concise shared code sample.
- Keep family-level routes useful as component indexes rather than duplicating every live demo.
- Preserve `/feedback-demo` and `/releases`, and keep existing `/components/...` family routes navigable.
- Retain the current Beauo visual identity, responsive behavior, accessibility affordances, and shared page/demo primitives.

## Non-goals

- Reproduce shadcn branding, styles, package instructions, or implementation.
- Add a browser automation project or new dependencies.
- Change component library behavior or invent API details.

## Approaches considered

1. **One route per component, family-grouped sidebar (chosen):** component pages have stable direct URLs, with family landing routes and sidebar category groups. This best supports discovery and future automation while matching the reference's navigation pattern.
2. **Family routes with component anchor links:** smaller route surface, but components remain sections rather than independent destinations and direct component links are less robust.
3. **One interactive catalog/playground:** compact navigation but content and state become coupled, weakening component-level discovery and test isolation.

The first approach is selected as the closest match to the user's wording and example. Since the user was unavailable to clarify, individual component routes and retaining existing family pages as indexes are explicit implementation assumptions.

## Experience

Desktop navigation remains fixed in the left column. Under a “Components” group, component families are headings; each family contains individual component links. Current family routes act as concise index pages for those links. A component route presents one component at a time: its name and purpose, a live example or supported composition, usage code, and behavior/accessibility notes. Related component variants remain together on their component page.

```text
┌─────────────────────┬──────────────────────────────────────────┐
│ beauo               │ Button                                   │
│ Documentation       │ Purpose and API notes                    │
│                     │                                          │
│ Overview            │ Button variants                          │
│ Getting started     │ [Default] [Thick] [Disabled] [Loading]    │
│ Components          │                                          │
│  Core               │ Usage code                               │
│    BeauoPage        │ <Button ... />                           │
│    Not found        │                                          │
│  Actions            │ Behavior and accessibility notes         │
│    Button           │                                          │
│    Link             │                                          │
│  Forms              │                                          │
│    Checkbox         │                                          │
│    ...              │                                          │
│ Releases            │                                          │
└─────────────────────┴──────────────────────────────────────────┘
```

On narrow screens, preserve the current accessible navigation disclosure and show category labels with component links inside it. Each link points to a stable deep route.

## Constraints and implementation calls

- Continue using the existing Blazor WebAssembly app, current documentation layout, `DocumentationPage`, `ComponentExample`, and installed component APIs.
- Keep the existing color/type tokens and responsive two-column layout; this is an information-architecture refinement, not a visual identity replacement.
- Assign readable stable slugs under family routes (for example, `/components/actions/button`). Keep current family URLs as indexes. Preserve `/feedback-demo` and `/releases`.
- Give standalone pages for all 39 current public Razor components. Related components may appear as dependencies in a demo but still receive their own reference page.
- Keep style utilities/design tokens on the existing styling guide rather than treating them as Razor component routes.
- Avoid duplicate full demos on both family pages and component detail pages; family pages primarily index their members.
- Do not overwrite or revert unrelated user changes in the dirty worktree.

## Remaining builder decisions

- Choose stable page titles/descriptions and explanatory notes based on actual component parameters and behavior.
- Reuse the shared example primitives and create only the smallest shared navigation/data helpers needed to avoid duplicating route metadata.
- Verify all 39 components appear in the sidebar and have a working direct route; verify family pages and legacy URLs remain usable.
