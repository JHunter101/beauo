# Demo color token alignment

## Intent and goals
Remove the demo's duplicated hard-coded `--docs-*` palette and use the shared, theme-aware color tokens throughout its styles. Preserve the existing light/dark theme behavior and accessible status, focus, and error styling. No new color token is needed.

## Non-goals and constraints
Do not redesign the demo or change the shared token palette. Keep the existing `color-scheme` declarations and theme toggle. Edit Sass sources only; generated CSS remains build output.

## Approaches
- **Chosen: direct token references.** Use `--rgb-main-fg`/`--rgb-main-bg` for text and page backgrounds, semantic token colors for accents/status, and foreground transparency for neutral surfaces, borders, code, and hover states. This removes the extra demo-specific alias layer.
- **Alternative: retain `--docs-*` aliases.** Map each alias to shared tokens. This keeps readable role names but retains the additional variable layer the request seeks to remove.

## Implementation calls
Use the existing semantic token mappings so colors adapt to the demo's `data-theme="dark"` attribute. Keep native `color-scheme` behavior and replace the remaining standalone error colors with existing shared tokens. Validate by building Web.Client and checking that no `--docs-*` references or duplicated palette values remain in Sass sources.
