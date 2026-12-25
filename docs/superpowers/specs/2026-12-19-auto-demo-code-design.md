# Auto-generated demo code design

## Intent
Make documentation examples easier to maintain: the code shown with each live demo should come from the Razor markup that actually renders it, rather than a separately maintained string.

## Goals
- Generate snippets for component demos from the source markup inside each `ComponentExample`.
- Keep the existing Razor authoring model and demo behavior.
- Do not require demo authors to maintain a separate code snippet.

## Non-goals
- Redesign the documentation site's visual style or component API.
- Rebuild every demo around a new shared data model.
- Change how the demo components behave.

## Constraints
Blazor renders `RenderFragment` content and does not expose its original Razor source at runtime. The client project is WebAssembly, so source must be made available as part of the build output; runtime-rendered HTML is not a suitable source for API examples.

## Approaches
1. Embed the documentation page Razor sources and extract the matching `ComponentExample` body by its existing literal `Id` (chosen). This preserves page authoring and keeps displayed code tied to the live markup.
2. Replace demos with a shared declarative model that generates both rendering and snippets. Rejected because it would require a broad rewrite and constrain arbitrary Razor examples.
3. Keep hand-written code strings. Rejected because it preserves the duplication the request is intended to remove.

## Design
Add a source lookup/extraction helper that maps each unique example ID to its inner Razor markup, trims common indentation, and reports a clear error if an example cannot be found. `ComponentExample` displays this generated markup regardless of any legacy `Code` attribute, which remains optional for source compatibility. New examples need no code string; existing examples and their interactions remain unchanged.
