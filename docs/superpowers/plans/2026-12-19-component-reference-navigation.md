# Beauo Component Reference Navigation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Give every current Beauo Razor component a separate direct reference route, grouped by family in the left navigation, while keeping existing category and legacy routes useful.

**Architecture:** Add one catalog of component families and detail links, use it for the responsive sidebar and family index pages, then move each existing component example into a dedicated reference route. Each detail page reuses the established `DocumentationPage` and `ComponentExample` primitives; category pages become concise indexes, with `/feedback-demo` and `/releases` retained.

**Tech Stack:** Blazor WebAssembly, Razor, scoped CSS, current Beauo components, existing MSTest/bUnit project; no new dependencies or browser test project.

**Spec:** `docs/superpowers/specs/2026-12-19-component-reference-navigation-design.md`

## Global Constraints

- Give standalone pages for all 39 current public Razor components.
- Group component links by family in the persistent left navigation.
- Keep current family URLs as indexes. Preserve `/feedback-demo` and `/releases`.
- Continue using the existing Blazor WebAssembly app, current documentation layout, `DocumentationPage`, `ComponentExample`, and installed component APIs.
- Retain the current Beauo visual identity, responsive behavior, accessibility affordances, and shared page/demo primitives.
- Do not add a browser automation project or new dependencies.
- Avoid duplicate full demos on both family pages and component detail pages; family pages primarily index their members.
- Do not overwrite or revert unrelated user changes in the dirty worktree.

## Review Focus

- Direct navigation to any of the 39 nested component URLs must render the intended page and not match a neighboring family route; add route coverage across every family in Tasks 2–6.
- Sidebar category headings and child links must remain usable with keyboard and at narrow widths; test link presence and active child selection in Task 1.
- Components that need a parent or provider (Tab/Tabs, ToastItem/ToastHost, PageTransitionPage/PageTransition) must still have a valid standalone reference that explains and demonstrates the supported composition; cover in the owning family task.
- Existing `/feedback-demo` and `/releases` destinations must continue to resolve; assert in Task 5 and Task 6.
- Family index pages must not accidentally retain stale or duplicate demo markup after examples move to detail pages; verify representative indexes in each family task.

---

### Task 1: Component catalog and grouped sidebar

**Files:**
- Create: `Web.Client/Components/Documentation/ComponentNavigation.cs`
- Modify: `Web.Client/Layout/MainLayout.razor`
- Modify: `Web.Client/Layout/MainLayout.razor.css`
- Modify: `Web.Client/Pages/ComponentIndex.razor`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- `ComponentNavigationItem(string Name, string Href)` stores one component label and canonical route.
- `ComponentNavigationGroup(string Name, string Href, IReadOnlyList<ComponentNavigationItem> Components)` stores one family label, current family-index route, and its children.
- `ComponentNavigation.Groups` is an ordered read-only list containing exactly 39 distinct component entries. `ComponentNavigation.StylingHref` is `/components/styling` and remains outside the component count.
- Sidebar renders each family heading and its child links; family headings link to the current category URL.

- [ ] Add failing test `LayoutRenders39ComponentLinksGroupedByFamily`; render MainLayout and assert 39 detail links with distinct hrefs, `/components/actions/button`, visible family labels, and the separate styling guide link.
- [ ] Run `DocumentationSiteTests`; expected result: the new test fails on the current sidebar because it has no detail links.
- [ ] Implement the typed catalog with stable kebab-case routes grouped under `/components/{family}/{component}`; include `StylingHref` separately.
- [ ] Render the catalog in `MainLayout` under the existing accessible documentation navigation and retain the mobile disclosure, skip link, toast host, and active-link styling.
- [ ] Update `/components` to show compact family groups and direct links without repeating the live examples.
- [ ] Run `DocumentationSiteTests`; expected result: the new test and existing layout test pass.

### Task 2: Core and action component references

**Files:**
- Modify: `Web.Client/Pages/Components/Core.razor`
- Modify: `Web.Client/Pages/Components/Actions.razor`
- Create: `Web.Client/Pages/ComponentDetails/Core/BeauoPage.razor`
- Create: `Web.Client/Pages/ComponentDetails/Core/BeauoPageNotFound.razor`
- Create: `Web.Client/Pages/ComponentDetails/Core/PageTransition.razor`
- Create: `Web.Client/Pages/ComponentDetails/Core/PageTransitionPage.razor`
- Create: `Web.Client/Pages/ComponentDetails/Actions/Button.razor`
- Create: `Web.Client/Pages/ComponentDetails/Actions/Link.razor`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes `ComponentNavigation.Groups` from Task 1 and the existing shared documentation components.
- Produces routes `/components/core/beauo-page`, `/components/core/beauo-page-not-found`, `/components/core/page-transition`, `/components/core/page-transition-page`, `/components/actions/button`, and `/components/actions/link`; family routes become indexes.

- [ ] Add failing tests `ButtonReferenceRouteShowsGroupedVariants` and `PageTransitionReferenceRouteExplainsComposition`; navigate to the new URLs and assert the title, demo controls/markup, and associated usage-code disclosure.
- [ ] Run those tests and confirm the routes currently fail to resolve.
- [ ] Move core and action examples to the six detail pages; keep variants together on their component page and explain valid transition composition.
- [ ] Convert `/components/core` and `/components/actions` to component indexes using the catalog; do not retain duplicate demo examples.
- [ ] Update the existing button-variant test to target `/components/actions/button` and assert the grouped variants there.
- [ ] Run the focused documentation tests and build `Web.Client\Web.Client.csproj`; expected result: tests pass and build succeeds.

### Task 3: Form component references

**Files:**
- Modify: `Web.Client/Pages/Components/Forms.razor`
- Create: `Web.Client/Pages/ComponentDetails/Forms/Checkbox.razor`
- Create: `Web.Client/Pages/ComponentDetails/Forms/CheckboxGroup.razor`
- Create: `Web.Client/Pages/ComponentDetails/Forms/Field.razor`
- Create: `Web.Client/Pages/ComponentDetails/Forms/Fieldset.razor`
- Create: `Web.Client/Pages/ComponentDetails/Forms/Input.razor`
- Create: `Web.Client/Pages/ComponentDetails/Forms/RadioGroup.razor`
- Create: `Web.Client/Pages/ComponentDetails/Forms/Select.razor`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes Task 1 catalog and Task 2 component-page conventions.
- Produces a standalone route for each of the seven existing form components under `/components/forms/{slug}`; `/components/forms` becomes their family index.

- [ ] Add failing tests `InputReferenceHasLabeledResettableExample`, `CheckboxGroupReferenceHasLabeledOptions`, and `SelectReferenceHasLabeledOptions`; navigate directly and assert title and live form semantics.
- [ ] Run the targeted tests and confirm the new routes fail to resolve.
- [ ] Move each existing form example into its own page with deterministic initial values and only the relevant controls; keep reset actions on stateful examples.
- [ ] Convert `/components/forms` into a concise catalog-backed index.
- [ ] Update `FormsPageResetsItsInputsToDocumentedDefaults` to `InputReferenceResetsItsValueToDocumentedDefault` and test the reset action on the Input route.
- [ ] Run all documentation tests; expected result: form-route and reset tests pass.

### Task 4: Layout and typography references

**Files:**
- Modify: `Web.Client/Pages/Components/Layout.razor`
- Modify: `Web.Client/Pages/Components/Typography.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/Column.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/Container.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/Grid.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/HR.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/Row.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/StackResponsive.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/Tab.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/Tabs.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/Timeline.razor`
- Create: `Web.Client/Pages/ComponentDetails/Layout/TimelineItem.razor`
- Create: `Web.Client/Pages/ComponentDetails/Typography/DateText.razor`
- Create: `Web.Client/Pages/ComponentDetails/Typography/Heading.razor`
- Create: `Web.Client/Pages/ComponentDetails/Typography/InlineList.razor`
- Create: `Web.Client/Pages/ComponentDetails/Typography/InlineListItem.razor`
- Create: `Web.Client/Pages/ComponentDetails/Typography/Paragraph.razor`
- Create: `Web.Client/Pages/ComponentDetails/Typography/Text.razor`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes Task 1 catalog and existing stable tabs/timeline/typography APIs.
- Produces standalone routes under `/components/layout/{slug}` and `/components/typography/{slug}`; the two family routes become indexes.

- [ ] Add failing route tests for Tabs, TimelineItem, and DateText.
- [ ] Run the targeted tests and confirm each detail route fails before implementation.
- [ ] Move the existing layout and typography examples to the 16 detail pages; demonstrate Tab through Tabs and TimelineItem through Timeline, and use fixed text/dates.
- [ ] Convert the family routes into catalog-backed indexes without duplicate demo sections.
- [ ] Run the targeted tests and build Web.Client; expected result: routes render with accessible examples and the build succeeds.

### Task 5: Feedback and animation references

**Files:**
- Modify: `Web.Client/Pages/FeedbackDemo.razor`
- Modify: `Web.Client/Pages/Components/Animation.razor`
- Create: `Web.Client/Pages/ComponentDetails/Feedback/ActionLog.razor`
- Create: `Web.Client/Pages/ComponentDetails/Feedback/Loader.razor`
- Create: `Web.Client/Pages/ComponentDetails/Feedback/ToastHost.razor`
- Create: `Web.Client/Pages/ComponentDetails/Feedback/ToastItem.razor`
- Create: `Web.Client/Pages/ComponentDetails/Animation/FlipWrapper.razor`
- Create: `Web.Client/Pages/ComponentDetails/Animation/ShakeWrapper.razor`
- Create: `Web.Client/Pages/Components/Feedback.razor`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes the current `ToastService`, `SessionActionLog`, `ActionReporter`, and animation wrapper APIs.
- Produces four feedback and two animation detail routes, preserves `/feedback-demo`, and provides `/components/feedback` as a family entry that links to all feedback references and the legacy interactive demo.

- [ ] Add failing tests `ToastHostReferenceExplainsSharedHost` and `FeedbackIndexLinksToReferencesAndLegacyDemo`; assert a direct ToastHost route, family link targets, and `/feedback-demo` still renders its combined interactive example.
- [ ] Run the targeted tests and observe the expected failures before adding the routes.
- [ ] Move supported feedback and animation demos onto the six component pages; preserve action-history connect/dispose behavior, manual toast behavior, explicit replay triggers, and reduced-motion notes.
- [ ] Keep `/feedback-demo` functional as the existing combined interactive demo and make `/components/feedback` the category index.
- [ ] Run focused feedback/animation tests and build Web.Client; expected result: all target URLs resolve and the build succeeds.

### Task 6: Graphics, shape, and documentation references

**Files:**
- Modify: `Web.Client/Pages/Components/Visuals.razor`
- Modify: `Web.Client/Pages/Components/Documentation.razor`
- Create: `Web.Client/Pages/ComponentDetails/Graphics/SvgIcon.razor`
- Create: `Web.Client/Pages/ComponentDetails/Shapes/Shape.razor`
- Create: `Web.Client/Pages/ComponentDetails/Documentation/Release.razor`
- Create: `Web.Client/Pages/ComponentDetails/Documentation/ReleaseNotesTimeline.razor`
- Test: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes the Task 1 catalog, actual `ShapeContent`/token APIs, local SVG asset, and existing release history.
- Produces four standalone component reference routes while `/components/visuals` and `/components/documentation` remain family indexes; `/components/styling` remains the utility/token guide.

- [ ] Add failing direct-route tests for SvgIcon, Shape, and Release.
- [ ] Run the targeted tests and confirm those routes fail to resolve.
- [ ] Move the graphics, shape, and release component examples to four dedicated reference pages; use the local SVG asset and keep release facts identical to `/releases`.
- [ ] Convert the existing visuals and documentation routes into concise indexes and retain the styling guide as a separate non-component page.
- [ ] Run route tests and build Web.Client; expected result: all pages compile and release history remains factual and intact.

### Task 7: Final catalog and regression verification

**Files:**
- Verify: `Web.Client/Pages`, `Web.Client/Layout`, `Web.Client/Components/Documentation`
- Modify if needed: `tests/beauo.style.Tests/DocumentationSiteTests.cs`

**Interfaces:**
- Consumes all 39 component routes and family index routes from Tasks 1–6.
- Produces a full component catalog with stable individual routes, sidebar grouping, family indexes, and legacy release/demo URLs.

- [ ] Add/complete a table-driven assertion that every route in `ComponentNavigation.Groups` directly resolves to its expected heading and one documentation example.
- [ ] Run the targeted route test and address any missing/duplicate routes.
- [ ] Build `Web.Client\Web.Client.csproj`; expected result: successful compilation.
- [ ] Run `tests\beauo.style.Tests\beauo.style.Tests.csproj`; expected result: all existing and new tests pass.
- [ ] Check the 39 Razor components under `beauo.style\Components` against the catalog and confirm each has exactly one canonical component route.
- [ ] Inspect desktop and narrow navigation source/rendering, active links, keyboard disclosure, and direct nested-route behavior; document any browser-only checks that cannot run in this environment.
