namespace Web.Client.Components.Documentation;

public sealed record ComponentNavigationItem(string Name, string Href, string Description);

public sealed record ComponentNavigationGroup(
    string Name,
    string Href,
    IReadOnlyList<ComponentNavigationItem> Components);

public static class ComponentNavigation
{
    public const string STYLING_HREF = "/components/styling";

    public static string ToBaseRelativeHref(string href) => href.TrimStart('/');

    public static string DemoId(string componentHref)
        => $"component-demo-{componentHref["/components/".Length..].Replace('/', '-')}";

    public static string ToDocumentationHref(ComponentNavigationItem component)
        => ToBaseRelativeHref(component.Href);

    public static IEnumerable<ComponentNavigationItem> Examples(ComponentNavigationGroup group)
        => group.Components.Where(component => component.Href is not
            ("/components/layout/tab" or "/components/layout/timeline-item" or
             "/components/layout/resizable-panel" or "/components/layout/resizable-handle" or
             "/components/data/data-table-column" or "/components/typography/inline-list-item" or
              "/components/feedback/toast-item" or "/components/documentation/release"))
        .Select(component => component.Href switch
        {
            "/components/actions/button" => component with { Name = "Buttons" },
            "/components/forms/checkbox" => component with { Name = "Checkboxes, switches and toggles" },
            "/components/feedback/toast-host" => component with { Name = "Toasts" },
            "/components/documentation/release-notes-timeline" => component with { Name = "Release Notes" },
            "/components/layout/tabs" => component with { Name = "Tabs" },
            "/components/layout/timeline" => component with { Name = "Timeline" },
            "/components/layout/resizable-panel-group" => component with { Name = "Resizable panels" },
            "/components/data/data-table" => component with { Name = "DataTable" },
            "/components/typography/inline-list" => component with { Name = "Lists" },
            _ => component
        });

    public static IReadOnlyList<ComponentNavigationGroup> Groups { get; } = new[]
    {
        new ComponentNavigationGroup("Core", "/components/core", new[]
        {
            new ComponentNavigationItem("Page", "/components/core/beauo-page", "Wrap page content in Beauo's page container. Set NoScroll when the page itself owns scrolling."),
            new ComponentNavigationItem("Page Not Found", "/components/core/beauo-page-not-found", "Render Beauo's not-found view when an application route cannot be resolved.")
        }),
        new ComponentNavigationGroup("Actions", "/components/actions", new[]
        {
            new ComponentNavigationItem("Button", "/components/actions/button", "Use Button to trigger an action."),
            new ComponentNavigationItem("Link", "/components/actions/link", "Use Link for navigation. Use AsButton when a navigation link should receive button styling without losing link semantics.")
        }),
        new ComponentNavigationGroup("Forms", "/components/forms", new[]
        {
            new ComponentNavigationItem("Checkbox", "/components/forms/checkbox", "Compare checkboxes, switches, and toggle buttons for selectable settings and actions."),
            new ComponentNavigationItem("Fieldset", "/components/forms/fieldset", "Use Fieldset to group related form controls under a shared legend."),
            new ComponentNavigationItem("TextInput", "/components/forms/input", "Use TextInput for a labeled text value controlled by the parent page."),
            new ComponentNavigationItem("MultiSelect", "/components/forms/multi-select", "Use MultiSelect to choose several searchable options while keeping the selected values controlled by the parent."),
            new ComponentNavigationItem("ButtonGroup", "/components/forms/button-group", "Use ButtonGroup for a single choice from a visually connected set of options."),
            new ComponentNavigationItem("RadioGroup", "/components/forms/radio-group", "Use RadioGroup when a person must select one option from a labeled set."),
            new ComponentNavigationItem("Select", "/components/forms/select", "Use Select for a labeled choice from searchable options.")
        }),
        new ComponentNavigationGroup("Feedback", "/components/feedback", new[]
        {
            new ComponentNavigationItem("ActionLog", "/components/feedback/action-log", "Use ActionLog to display recent events collected from connected action sources."),
            new ComponentNavigationItem("Alert", "/components/feedback/alert", "Present persistent feedback in page content with severity, optional title, and optional dismissal."),
            new ComponentNavigationItem("Dialog", "/components/feedback/dialog", "Present flexible modal content with a title, body, and optional footer."),
            new ComponentNavigationItem("Drawer", "/components/feedback/drawer", "Present contextual tools or settings in a panel that enters from a chosen edge of the screen."),
            new ComponentNavigationItem("Loader", "/components/feedback/loader", "Use Loader to render a loading fragment until its required value is available."),
            new ComponentNavigationItem("ProgressIndicator", "/components/feedback/progress-indicator", "Show a known percentage as a bar or indicate unknown-duration work with a circle."),
            new ComponentNavigationItem("ToastHost", "/components/feedback/toast-host", "Use one shared ToastHost to place, announce, and dismiss notifications across the application."),
            new ComponentNavigationItem("ToastItem", "/components/feedback/toast-item", "ToastItem is created and managed by ToastHost for each visible notification; applications normally publish notifications through ToastService instead of rendering items directly."),
            new ComponentNavigationItem("Tooltip", "/components/feedback/tooltip", "Explain a term in context without taking the reader away from the description.")
        }),
        new ComponentNavigationGroup("Layout", "/components/layout", new[]
        {
            new ComponentNavigationItem("Accordion", "/components/layout/accordion", "Reveal related content on demand while keeping its state mounted."),
            new ComponentNavigationItem("Breadcrumb", "/components/layout/breadcrumb", "Use Breadcrumb to show a page's location in a hierarchy, with optional collapsing for long paths."),
            new ComponentNavigationItem("Column", "/components/layout/column", "Use Column to arrange related content vertically with consistent spacing."),
            new ComponentNavigationItem("Container", "/components/layout/container", "Use Container to keep a title, optional subtitle, and related content together."),
            new ComponentNavigationItem("Grid", "/components/layout/grid", "Use Grid to arrange content into a defined number of responsive columns."),
            new ComponentNavigationItem("Separator", "/components/layout/separator", "Use Separator to separate related sections with the library's horizontal rule."),
            new ComponentNavigationItem("Row", "/components/layout/row", "Use Row to arrange related content horizontally with consistent spacing."),
            new ComponentNavigationItem("ResizableHandle", "/components/layout/resizable-handle", "Use ResizableHandle between adjacent panels to expose their shared boundary and accessible name."),
            new ComponentNavigationItem("ResizablePanel", "/components/layout/resizable-panel", "Use ResizablePanel as a bounded section within a ResizablePanelGroup."),
            new ComponentNavigationItem("ResizablePanelGroup", "/components/layout/resizable-panel-group", "Use ResizablePanelGroup to arrange panels along a horizontal or vertical axis and coordinate their sizes."),
            new ComponentNavigationItem("ScrollArea", "/components/layout/scroll-area", "Use ScrollArea to keep overflowing content inside a bounded, scrollable container."),
            new ComponentNavigationItem("StackResponsive", "/components/layout/stack-responsive", "Use StackResponsive when content should stack vertically on narrow screens and flow horizontally at the responsive breakpoint."),
            new ComponentNavigationItem("Tab", "/components/layout/tab", "Tab defines one panel in a Tabs group and must be composed inside its parent Tabs component."),
            new ComponentNavigationItem("Tabs", "/components/layout/tabs", "Use Tabs to coordinate a labeled set of Tab panels with accessible selection behavior."),
            new ComponentNavigationItem("Timeline", "/components/layout/timeline", "Use Timeline as the parent for a titled sequence of TimelineItem entries."),
            new ComponentNavigationItem("TimelineItem", "/components/layout/timeline-item", "Use TimelineItem for a dated entry inside a parent Timeline.")
        }),
        new ComponentNavigationGroup("Data", "/components/data", new[]
        {
            new ComponentNavigationItem("DataTable", "/components/data/data-table", "Use DataTable for typed rows, sortable columns, search, custom cells, selection, and empty states."),
            new ComponentNavigationItem("DataTableColumn", "/components/data/data-table-column", "Define typed headers, cell values, sorting behavior, and custom cell content for DataTable.")
        }),
        new ComponentNavigationGroup("Typography", "/components/typography", new[]
        {
            new ComponentNavigationItem("DateTimeText", "/components/typography/date-time-text", "Use DateTimeText to format DateOnly, DateTime, DateTimeOffset, and TimeOnly values consistently."),
            new ComponentNavigationItem("DescriptionList", "/components/typography/description-list", "Use DescriptionList to group term and description pairs into semantic rows."),
            new ComponentNavigationItem("Heading", "/components/typography/heading", "Use Heading for semantic section headings, choosing the level from document structure rather than appearance."),
            new ComponentNavigationItem("InlineList", "/components/typography/inline-list", "Use InlineList to render short related values as a semantic list."),
            new ComponentNavigationItem("InlineListItem", "/components/typography/inline-list-item", "Use InlineListItem for each related value inside a parent InlineList."),
            new ComponentNavigationItem("Paragraph", "/components/typography/paragraph", "Use Paragraph for block text with the library's typography size, color, and alignment options."),
            new ComponentNavigationItem("Text", "/components/typography/text", "Use Text to style inline content without changing its semantic element.")
        }),
        new ComponentNavigationGroup("Animation", "/components/animation", new[]
        {
            new ComponentNavigationItem("FlipWrapper", "/components/animation/flip-wrapper", "Use FlipWrapper to replay a flip animation when its AnimationToken changes."),
            new ComponentNavigationItem("ShakeWrapper", "/components/animation/shake-wrapper", "Use ShakeWrapper to replay a shake animation when its AnimationToken changes.")
        }),
        new ComponentNavigationGroup("Visuals", "/components/visuals", new[]
        {
            new ComponentNavigationItem("Shape", "/components/visuals/shape", "Use Shape to render short labels with a shape style and paired background and text color tokens."),
            new ComponentNavigationItem("SvgIcon", "/components/visuals/svg-icon", "Render local SVG assets at a consistent square size with meaningful or decorative alternative text.")
        }),
        new ComponentNavigationGroup("Releases", "/components/documentation", new[]
        {
            new ComponentNavigationItem("Release", "/components/documentation/release", "Describe one release with a version, date, summary, and only the change sections that apply."),
            new ComponentNavigationItem("ReleaseNotesTimeline", "/components/documentation/release-notes-timeline", "Wrap a sequence of Release entries in the titled release-history timeline.")
        })
    };
}