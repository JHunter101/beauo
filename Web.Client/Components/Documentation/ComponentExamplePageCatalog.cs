using ComponentActions = Web.Client.Pages.ComponentDetails.Actions;
using ComponentAnimation = Web.Client.Pages.ComponentDetails.Animation;
using ComponentCore = Web.Client.Pages.ComponentDetails.Core;
using ComponentData = Web.Client.Pages.ComponentDetails.Data;
using ComponentDocumentation = Web.Client.Pages.ComponentDetails.Documentation;
using ComponentFeedback = Web.Client.Pages.ComponentDetails.Feedback;
using ComponentForms = Web.Client.Pages.ComponentDetails.Forms;
using ComponentLayout = Web.Client.Pages.ComponentDetails.Layout;
using ComponentShapes = Web.Client.Pages.ComponentDetails.Shapes;
using ComponentTypography = Web.Client.Pages.ComponentDetails.Typography;
using ComponentVisuals = Web.Client.Pages.ComponentDetails.Graphics;

namespace Web.Client.Components.Documentation;

internal sealed record ComponentExamplePage(string Name, string DemoId, Type ComponentType);

internal static class ComponentExamplePageCatalog
{
    private static readonly IReadOnlyDictionary<string, Type> ComponentTypes = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        ["/components/actions/button"] = typeof(ComponentActions.Button),
        ["/components/actions/link"] = typeof(ComponentActions.Link),
        ["/components/animation/flip-wrapper"] = typeof(ComponentAnimation.FlipWrapper),
        ["/components/animation/shake-wrapper"] = typeof(ComponentAnimation.ShakeWrapper),
        ["/components/core/beauo-page"] = typeof(ComponentCore.BeauoPage),
        ["/components/core/beauo-page-not-found"] = typeof(ComponentCore.BeauoPageNotFound),
        ["/components/data/data-table"] = typeof(ComponentData.DataTable),
        ["/components/data/data-table-column"] = typeof(ComponentData.DataTableColumn),
        ["/components/documentation/release"] = typeof(ComponentDocumentation.Release),
        ["/components/documentation/release-notes-timeline"] = typeof(ComponentDocumentation.ReleaseNotesTimeline),
        ["/components/feedback/action-log"] = typeof(ComponentFeedback.ActionLog),
        ["/components/feedback/alert"] = typeof(ComponentFeedback.Alert),
        ["/components/feedback/dialog"] = typeof(ComponentFeedback.Dialog),
        ["/components/feedback/drawer"] = typeof(ComponentFeedback.Drawer),
        ["/components/feedback/loader"] = typeof(ComponentFeedback.Loader),
        ["/components/feedback/progress-indicator"] = typeof(ComponentFeedback.ProgressIndicator),
        ["/components/feedback/toast-host"] = typeof(ComponentFeedback.ToastHost),
        ["/components/feedback/toast-item"] = typeof(ComponentFeedback.ToastItem),
        ["/components/feedback/tooltip"] = typeof(ComponentFeedback.Tooltip),
        ["/components/forms/checkbox"] = typeof(ComponentForms.Checkbox),
        ["/components/forms/button-group"] = typeof(ComponentForms.ButtonGroup),
        ["/components/forms/fieldset"] = typeof(ComponentForms.Fieldset),
        ["/components/forms/input"] = typeof(ComponentForms.Input),
        ["/components/forms/multi-select"] = typeof(ComponentForms.MultiSelect),
        ["/components/forms/radio-group"] = typeof(ComponentForms.RadioGroup),
        ["/components/forms/select"] = typeof(ComponentForms.Select),
        ["/components/layout/accordion"] = typeof(ComponentLayout.Accordion),
        ["/components/layout/breadcrumb"] = typeof(ComponentLayout.Breadcrumb),
        ["/components/layout/column"] = typeof(ComponentLayout.Column),
        ["/components/layout/container"] = typeof(ComponentLayout.Container),
        ["/components/layout/grid"] = typeof(ComponentLayout.Grid),
        ["/components/layout/resizable-handle"] = typeof(ComponentLayout.ResizableHandle),
        ["/components/layout/resizable-panel"] = typeof(ComponentLayout.ResizablePanel),
        ["/components/layout/resizable-panel-group"] = typeof(ComponentLayout.ResizablePanelGroup),
        ["/components/layout/row"] = typeof(ComponentLayout.Row),
        ["/components/layout/scroll-area"] = typeof(ComponentLayout.ScrollArea),
        ["/components/layout/separator"] = typeof(ComponentLayout.Separator),
        ["/components/layout/stack-responsive"] = typeof(ComponentLayout.StackResponsive),
        ["/components/layout/tab"] = typeof(ComponentLayout.Tab),
        ["/components/layout/tabs"] = typeof(ComponentLayout.Tabs),
        ["/components/layout/timeline"] = typeof(ComponentLayout.Timeline),
        ["/components/layout/timeline-item"] = typeof(ComponentLayout.TimelineItem),
        ["/components/typography/date-time-text"] = typeof(ComponentTypography.DateTimeText),
        ["/components/typography/description-list"] = typeof(ComponentTypography.DescriptionList),
        ["/components/typography/heading"] = typeof(ComponentTypography.Heading),
        ["/components/typography/inline-list"] = typeof(ComponentTypography.InlineList),
        ["/components/typography/inline-list-item"] = typeof(ComponentTypography.InlineListItem),
        ["/components/typography/paragraph"] = typeof(ComponentTypography.Paragraph),
        ["/components/typography/text"] = typeof(ComponentTypography.Text),
        ["/components/visuals/shape"] = typeof(ComponentShapes.Shape),
        ["/components/visuals/svg-icon"] = typeof(ComponentVisuals.SvgIcon)
    };

    public static ComponentExamplePage ForHref(string componentHref)
    {
        return !ComponentTypes.TryGetValue(componentHref, out Type? componentType)
            ? throw new InvalidOperationException($"No live example is registered for '{componentHref}'.")
            : new(componentHref, ComponentNavigation.DemoId(componentHref), componentType);
    }
}