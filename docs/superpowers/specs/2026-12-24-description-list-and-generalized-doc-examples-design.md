# Description Lists and Generalized Documentation Examples

## Intent

Make Beauo documentation examples teach reusable component use, not only the specific scenario shown. Keep each useful concrete sample and add a plain explanation of the broader pattern it demonstrates. Use semantic description lists for genuine term-to-description/value relationships.

## Goals

- Add reusable `DescriptionList`, `DescriptionListTerm`, and `DescriptionListDescription` components in the framework-independent typography component family. They render `<dl>`, `<dt>`, and `<dd>` respectively and accept rendered child content.
- Avoid component-specific visual styling. Compose with existing Beauo components and spacing tokens where needed.
- Use the list in documentation where a term/value relationship is more accurate than prose, cards, or a table, including DateTimeText samples, icon-name pairs, release metadata, and suitable live status summaries.
- Review all documentation component examples; retain concrete values/scenarios while explicitly linking them to the generic use case where that connection is missing.
- Preserve semantic tables, interaction-focused instructions, and examples already written at the general-use level.

## Non-goals

- No new visual theme, page-specific CSS, or changes to the Beauo design tokens.
- Do not turn prose, workflows, timelines, or genuinely tabular data into description lists.
- Do not replace real component examples with abstract placeholders.

## Approaches considered

1. Repeat native `<dl>`, `<dt>`, and `<dd>` markup in each documentation page. This avoids new API surface but duplicates markup and does not provide reusable rendered components.
2. Add a semantic component trio for the list, term, and description, following existing composed components such as InlineList/InlineListItem. This provides consistent semantics and lets terms/descriptions host arbitrary rendered content; chosen because reuse and rendered slots are explicit requirements.
3. Use a visual card or generic key/value table. Cards would repeat the styling problem, and tables are wrong for non-tabular term/description relationships.

## Constraints and implementation calls

- Add the components under `beauo.style/Components/Typography/`, with no bespoke stylesheet.
- Document the component trio together on the `DescriptionList` reference page and include parameter/source metadata in the existing documentation catalog.
- Apply description lists only to real definitions or concise label/value output. Leave component-family and parameter tables as tables.
- Retain all concrete values and interactions; add a specific sentence connecting each currently narrow example to its broader applicable pattern.
- Cover semantic rendering and rich child content with component tests, and verify updated documentation through the existing site tests.
