# Markup Attribute Cleanup Design

## Intent
Remove redundant HTML `id` and `class` attributes from Beauo components and the Web.Client demos/documentation without changing presentation, accessibility, navigation, or runtime behavior.

## Goals and constraints
- Audit Razor markup in `beauo.style/Components` and `Web.Client`.
- Keep an attribute when it is used by a stylesheet, a fragment/navigation target, JavaScript/runtime behavior, or an accessibility relationship such as `aria-labelledby` or `aria-controls`.
- Remove only attributes with no such consumer; do not strip classes or IDs indiscriminately.
- Preserve the existing staged and unstaged workspace changes and avoid unrelated refactors.

## Approaches considered
1. Audit all component and demo markup against stylesheets, links, ARIA references, and runtime selectors. Recommended: matches the requested breadth and avoids behavior changes.
2. Limit cleanup to documentation/demo markup. Rejected: leaves library component markup outside the requested cleanup.
3. Remove every ID/class not explicitly used by CSS or navigation. Rejected: can break accessibility and JavaScript behavior.

## Implementation
Use repository searches to verify references before removing any candidate attribute, make focused edits, then run the Web.Client and style test/build validation that covers the touched projects. `SvgCheatSheet` grid classes are retained because its colocated stylesheet uses them; its section ID is removable if the repo-wide reference audit confirms no consumer.
