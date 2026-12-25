# Shared dropdown design

## Intent
Extract a reusable dropdown from the repeated Select, MultiSelect, and Button additional-actions popups, then use it for the documentation header's settings and release-info controls. The goal is consistent popup behavior and less duplicated interaction code.

## Goals
- Provide shared trigger/menu composition, open/close state, outside-click dismissal, Escape dismissal, and accessible expanded/control state.
- Refactor Select and MultiSelect to use the shared dropdown while preserving search, option selection, disabled behavior, and their current focus behavior.
- Refactor Button additional actions to use the shared dropdown without changing primary-button or action-selection behavior.
- Use the dropdown for header settings and for release info; retain navigation to the existing release history page from the release dropdown.
- DataTable column filters already use MultiSelect, so they should use the shared dropdown automatically.

## Non-goals and constraints
- Do not change Select/MultiSelect public APIs or DataTable filtering semantics.
- Do not add a framework dependency or put Blazor-specific code in the framework-independent core package.
- Do not change the header's existing theme toggle behavior or remove the release-history destination.

## Approaches considered
1. Keep component-local implementations: smallest immediate edit, but leaves duplicate behavior and does not provide a reusable header dropdown.
2. Share only dropdown styles: reduces CSS duplication but leaves interaction state and dismissal behavior duplicated.
3. Extract a reusable Blazor dropdown primitive and migrate the relevant callsites: selected because it directly supports both the existing controls and header content while keeping specialized content in each caller.

## Implementation calls
- Put the reusable component in `beauo.style` and design its trigger/content API to support both selectable option panels and arbitrary header/action content.
- Keep Dropdown controlled: each caller owns its open state. Unmatched HTML attributes are forwarded to the trigger so specialized consumers can preserve attributes such as Button's destructive marker without coupling the shared component to consumer semantics.
- Preserve caller-specific search and selection logic; the shared component owns only popup interaction and shared accessibility behavior.
- Keep separate open state for the header's settings and release-info popovers, and keep the release-history link inside the latter.
- Include regression coverage for opening, outside dismissal, Escape/focus behavior, disabled cases, and existing consumer behavior.
