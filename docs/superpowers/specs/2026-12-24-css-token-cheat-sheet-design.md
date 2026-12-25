# CSS Token Cheat Sheet Design

## Intent

Add a quick reference page to the Blazor demo site so users can find every available CSS token grouped by category.

## Goals and constraints

- Add a `/css-cheat-sheet` route and a sidebar link, following the existing SVG cheat sheet and shared documentation components.
- Show all seven source-manifest categories: classes, properties, variables, spacing sizes, colors, semantic colors, and utility prefixes. Include the relevant C# names and CSS values; show color previews where useful.
- Use `beauo.style/DesignTokens/tokens.json` as the source of truth rather than maintaining a second token inventory.
- Do not change package boundaries, token definitions, or existing Styling and tokens content.

## Approaches

- Hand-maintain typed token entries in the page: straightforward to render, but duplicates the manifest and can become incomplete when tokens change.
- Render the source manifest in the demo page: keeps the listing complete and aligned with token generation; requires including the manifest as a page resource and parsing it in the demo.

Use the manifest-backed approach. The builder can choose the smallest implementation that preserves every manifest category and uses existing documentation styling.

## Non-goals

Search, copy-to-clipboard controls, token editing, and changes to the design-token generator are not required.
