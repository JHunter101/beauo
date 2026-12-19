namespace Web.Client.Components.Documentation;

public sealed record ComponentNavigationItem(string Name, string Href);

public sealed record ComponentNavigationGroup(
    string Name,
    string Href,
    IReadOnlyList<ComponentNavigationItem> Components);

public static class ComponentNavigation
{
    public const string StylingHref = "/components/styling";

    public static string ToBaseRelativeHref(string href) => href.TrimStart('/');

    public static IEnumerable<ComponentNavigationItem> Examples(ComponentNavigationGroup group) =>
        group.Components.Where(component => component.Href is not
            ("/components/layout/tab" or "/components/layout/timeline-item" or
             "/components/layout/resizable-panel" or "/components/layout/resizable-handle" or
             "/components/data/data-table-column" or "/components/typography/inline-list-item" or
             "/components/core/page-transition-page" or "/components/feedback/toast-item" or
             "/components/documentation/release"))
        .Select(component => component.Href switch
        {
            "/components/actions/button" => component with { Name = "Button and ButtonGroup" },
            "/components/forms/checkbox" => component with { Name = "Checkbox and CheckboxGroup" },
            "/components/core/page-transition" => component with { Name = "PageTransition and pages" },
            "/components/feedback/toast-host" => component with { Name = "ToastHost and items" },
            "/components/documentation/release-notes-timeline" => component with { Name = "Release timeline and entries" },
            "/components/layout/tabs" => component with { Name = "Tabs and Tab" },
            "/components/layout/timeline" => component with { Name = "Timeline and TimelineItem" },
            "/components/layout/resizable-panel-group" => component with { Name = "Resizable panels" },
            "/components/data/data-table" => component with { Name = "DataTable and columns" },
            "/components/typography/inline-list" => component with { Name = "InlineList and items" },
            _ => component
        });

    public static IReadOnlyList<ComponentNavigationGroup> Groups { get; } = new[]
    {
        new ComponentNavigationGroup("Core", "/components/core", new[]
        {
            new ComponentNavigationItem("BeauoPage", "/components/core/beauo-page"),
            new ComponentNavigationItem("BeauoPageNotFound", "/components/core/beauo-page-not-found"),
            new ComponentNavigationItem("PageTransition", "/components/core/page-transition"),
            new ComponentNavigationItem("PageTransitionPage", "/components/core/page-transition-page")
        }),
        new ComponentNavigationGroup("Actions", "/components/actions", new[]
        {
            new ComponentNavigationItem("Button", "/components/actions/button"),
            new ComponentNavigationItem("Link", "/components/actions/link"),
            new ComponentNavigationItem("ToggleButton", "/components/actions/toggle-button")
        }),
        new ComponentNavigationGroup("Forms", "/components/forms", new[]
        {
            new ComponentNavigationItem("Checkbox", "/components/forms/checkbox"),
            new ComponentNavigationItem("Field", "/components/forms/field"),
            new ComponentNavigationItem("Fieldset", "/components/forms/fieldset"),
            new ComponentNavigationItem("FormLabel", "/components/forms/form-label"),
            new ComponentNavigationItem("Input", "/components/forms/input"),
            new ComponentNavigationItem("MultiSelect", "/components/forms/multi-select"),
            new ComponentNavigationItem("RadioGroup", "/components/forms/radio-group"),
            new ComponentNavigationItem("Select", "/components/forms/select"),
            new ComponentNavigationItem("Switch", "/components/forms/switch")
        }),
        new ComponentNavigationGroup("Feedback", "/components/feedback", new[]
        {
            new ComponentNavigationItem("ActionLog", "/components/feedback/action-log"),
            new ComponentNavigationItem("Alert", "/components/feedback/alert"),
            new ComponentNavigationItem("Dialog", "/components/feedback/dialog"),
            new ComponentNavigationItem("Drawer", "/components/feedback/drawer"),
            new ComponentNavigationItem("Loader", "/components/feedback/loader"),
            new ComponentNavigationItem("ProgressIndicator", "/components/feedback/progress-indicator"),
            new ComponentNavigationItem("ToastHost", "/components/feedback/toast-host"),
            new ComponentNavigationItem("ToastItem", "/components/feedback/toast-item"),
            new ComponentNavigationItem("Tooltip", "/components/feedback/tooltip")
        }),
        new ComponentNavigationGroup("Layout", "/components/layout", new[]
        {
            new ComponentNavigationItem("Accordion", "/components/layout/accordion"),
            new ComponentNavigationItem("Breadcrumb", "/components/layout/breadcrumb"),
            new ComponentNavigationItem("Column", "/components/layout/column"),
            new ComponentNavigationItem("ContentPanel", "/components/layout/content-panel"),
            new ComponentNavigationItem("Container", "/components/layout/container"),
            new ComponentNavigationItem("Grid", "/components/layout/grid"),
            new ComponentNavigationItem("HeaderPanel", "/components/layout/header-panel"),
            new ComponentNavigationItem("PanelGroup", "/components/layout/panel-group"),
            new ComponentNavigationItem("Separator", "/components/layout/separator"),
            new ComponentNavigationItem("Row", "/components/layout/row"),
            new ComponentNavigationItem("ResizableHandle", "/components/layout/resizable-handle"),
            new ComponentNavigationItem("ResizablePanel", "/components/layout/resizable-panel"),
            new ComponentNavigationItem("ResizablePanelGroup", "/components/layout/resizable-panel-group"),
            new ComponentNavigationItem("ScrollArea", "/components/layout/scroll-area"),
            new ComponentNavigationItem("StackResponsive", "/components/layout/stack-responsive"),
            new ComponentNavigationItem("Tab", "/components/layout/tab"),
            new ComponentNavigationItem("Tabs", "/components/layout/tabs"),
            new ComponentNavigationItem("Timeline", "/components/layout/timeline"),
            new ComponentNavigationItem("TimelineItem", "/components/layout/timeline-item")
        }),
        new ComponentNavigationGroup("Data", "/components/data", new[]
        {
            new ComponentNavigationItem("DataTable", "/components/data/data-table"),
            new ComponentNavigationItem("DataTableColumn", "/components/data/data-table-column")
        }),
        new ComponentNavigationGroup("Typography", "/components/typography", new[]
        {
            new ComponentNavigationItem("DateText", "/components/typography/date-text"),
            new ComponentNavigationItem("Heading", "/components/typography/heading"),
            new ComponentNavigationItem("InlineList", "/components/typography/inline-list"),
            new ComponentNavigationItem("InlineListItem", "/components/typography/inline-list-item"),
            new ComponentNavigationItem("Paragraph", "/components/typography/paragraph"),
            new ComponentNavigationItem("Text", "/components/typography/text")
        }),
        new ComponentNavigationGroup("Animation", "/components/animation", new[]
        {
            new ComponentNavigationItem("FlipWrapper", "/components/animation/flip-wrapper"),
            new ComponentNavigationItem("ShakeWrapper", "/components/animation/shake-wrapper")
        }),
        new ComponentNavigationGroup("Graphics and shapes", "/components/visuals", new[]
        {
            new ComponentNavigationItem("Shape", "/components/visuals/shape"),
            new ComponentNavigationItem("SvgIcon", "/components/visuals/svg-icon")
        }),
        new ComponentNavigationGroup("Release components", "/components/documentation", new[]
        {
            new ComponentNavigationItem("Release", "/components/documentation/release"),
            new ComponentNavigationItem("ReleaseNotesTimeline", "/components/documentation/release-notes-timeline")
        })
    };
}