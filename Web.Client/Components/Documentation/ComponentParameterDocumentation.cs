using System.Reflection;
using Microsoft.AspNetCore.Components;

namespace Web.Client.Components.Documentation;

public sealed record ComponentParameterDocumentation(
    string ComponentName,
    string Name,
    string TypeName,
    bool IsRequired,
    string Description,
    string? ExampleHref);

internal sealed record ComponentParameterComponent(string Name, Type ComponentType, string ExampleHref);

internal sealed record ComponentParameterSection(
    string Name,
    IReadOnlyList<ComponentParameterDocumentation> Parameters);

internal sealed record ComponentParameterPage(
    string Href,
    string Name,
    string Description,
    IReadOnlyList<ComponentParameterSection> Sections,
    IReadOnlyList<ComponentExamplePage> Examples);

internal static class ComponentParameterDocumentationCatalog
{
    private static readonly IReadOnlyDictionary<string, string[]> GroupedComponents =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["/components/data/data-table"] = ["DataTable", "DataTableColumn"],
            ["/components/documentation/release-notes-timeline"] = ["ReleaseNotesTimeline", "Release"],
            ["/components/feedback/toast-host"] = ["ToastHost", "ToastItem"],
            ["/components/forms/checkbox"] = ["Checkbox", "CheckboxGroup", "Switch", "ToggleButton"],
            ["/components/forms/input"] = ["TextInput"],
            ["/components/layout/accordion"] = ["Accordion", "PanelGroup"],
            ["/components/layout/resizable-panel-group"] = ["ResizablePanelGroup", "ResizablePanel", "ResizableHandle"],
            ["/components/layout/tabs"] = ["Tabs", "Tab"],
            ["/components/layout/timeline"] = ["Timeline", "TimelineItem"],
            ["/components/typography/description-list"] = ["DescriptionList", "DescriptionListItem"],
            ["/components/typography/heading"] = ["Heading", "HeadingScope"],
            ["/components/typography/inline-list"] = ["InlineList", "InlineListItem"]
        };

    private static readonly IReadOnlyDictionary<string, string> SeparateExampleRoutes =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["DataTableColumn"] = "/components/data/data-table-column",
            ["Release"] = "/components/documentation/release",
            ["ToastItem"] = "/components/feedback/toast-item",
            ["ResizablePanel"] = "/components/layout/resizable-panel",
            ["ResizableHandle"] = "/components/layout/resizable-handle",
            ["Tab"] = "/components/layout/tab",
            ["TimelineItem"] = "/components/layout/timeline-item",
            ["InlineListItem"] = "/components/typography/inline-list-item"
        };

    private static readonly IReadOnlyDictionary<(string Component, string Parameter), string> ParameterExampleIds =
        new Dictionary<(string Component, string Parameter), string>
        {
            [("Button", "AdditionalActions")] = "button-additional-actions",
            [("Button", "Icon")] = "button-variants",
            [("Button", "IconOnly")] = "button-variants",
            [("Button", "IconLeft")] = "button-variants",
            [("Button", "IsDestructive")] = "button-variants",
            [("Button", "IsDisabled")] = "button-variants",
            [("Button", "OnClick")] = "button-variants",
            [("Button", "Size")] = "button-variants",
            [("Button", "Text")] = "button-variants",
            [("ButtonGroup", "Label")] = "button-group-example",
            [("ButtonGroup", "Options")] = "button-group-example",
            [("ButtonGroup", "Value")] = "button-group-example",
            [("ButtonGroup", "ValueChanged")] = "button-group-example",
            [("Checkbox", "IsDisabled")] = "checkbox-states",
            [("Checkbox", "ChildContent")] = "checkbox-states",
            [("Checkbox", "Children")] = "checkbox-nested",
            [("Checkbox", "Value")] = "checkbox-states",
            [("Checkbox", "ValueChanged")] = "checkbox-nested",
            [("CheckboxGroup", "Label")] = "checkbox-group-options",
            [("CheckboxGroup", "Options")] = "checkbox-group-options",
            [("CheckboxGroup", "Values")] = "checkbox-group-options",
            [("CheckboxGroup", "ValuesChanged")] = "checkbox-group-options",
            [("Switch", "ChildContent")] = "switch-example",
            [("Switch", "IsDisabled")] = "switch-example",
            [("Switch", "Value")] = "switch-example",
            [("Switch", "ValueChanged")] = "switch-example",
            [("ToggleButton", "Text")] = "checkbox-toggle-button-example",
            [("ToggleButton", "Value")] = "checkbox-toggle-button-example",
            [("ToggleButton", "ValueChanged")] = "checkbox-toggle-button-example",
            [("ToggleButton", "IsDisabled")] = "checkbox-toggle-button-example",
            [("ToggleButton", "Size")] = "checkbox-toggle-button-example",
            [("ToggleButton", "Icon")] = "checkbox-toggle-button-example",
            [("ToggleButton", "IconLeft")] = "checkbox-toggle-button-example",
            [("Tooltip", "TooltipContent")] = "tooltip-rich-content",
            [("Tooltip", "Pinnable")] = "tooltip-pinnable",
            [("Tooltip", "Title")] = "tooltip-pinnable",
            [("Tooltip", "Resize")] = "tooltip-pinnable",
            [("PanelGroup", "AllowMultiple")] = "panel-group-accordion",
            [("DataTable", "Striped")] = "data-table-unstriped",
            [("DataTableColumn", "CellTemplate")] = "data-table-column-example",
            [("DataTableColumn", "Field")] = "data-table-column-example",
            [("DataTableColumn", "Header")] = "data-table-column-example",
            [("DataTableColumn", "Property")] = "data-table-basic",
            [("DataTableColumn", "Searchable")] = "data-table-team",
            [("DataTableColumn", "Sortable")] = "data-table-column-example",
            [("DataTableColumn", "SortSelector")] = "data-table-column-example",
            [("DescriptionList", "ChildContent")] = "description-list-composition",
            [("DescriptionListItem", "Term")] = "description-list-composition",
            [("DescriptionListItem", "Description")] = "description-list-composition",
            [("Heading", "Level")] = "heading-scopes",
            [("HeadingScope", "Level")] = "heading-scopes",
            [("HeadingScope", "ChildContent")] = "heading-scopes"
        };

    private static readonly IReadOnlyDictionary<string, string> ParameterDescriptions =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ActiveKey"] = "Identifies the currently active item.",
            ["AdditionalActions"] = "Supplies the related actions shown with the primary action.",
            ["AdditionalAttributes"] = "Applies unmatched HTML attributes to the rendered element.",
            ["Align"] = "Controls how the content is aligned on the cross axis.",
            ["AllowMultiple"] = "Allows more than one item to be open at a time.",
            ["AriaDescribedBy"] = "Associates the control with the element or elements that describe it.",
            ["AriaInvalid"] = "Indicates whether the control has a validation error.",
            ["Alt"] = "Provides alternative text for the image.",
            ["AnimationToken"] = "Changing this value replays the animation.",
            ["AsButton"] = "Applies button styling while preserving the link's navigation semantics.",
            ["Bordered"] = "Adds a border around the component.",
            ["Caption"] = "Provides an accessible caption for the table.",
            ["CellTemplate"] = "Renders custom content for a data cell.",
            ["Changed"] = "Provides content rendered under the release's What's Changed section.",
            ["ChildContent"] = "Provides the content rendered inside the component.",
            ["Children"] = "Provides nested checkboxes whose selections determine the parent state.",
            ["Class"] = "Adds CSS classes to the rendered component.",
            ["Color"] = "Sets the component's color token.",
            ["Columns"] = "Sets the number of columns in the layout.",
            ["Compact"] = "Uses the component's compact spacing.",
            ["Content"] = "Provides the main content displayed by the component.",
            ["ControlBeforeLabel"] = "Places the form control before its label.",
            ["Culture"] = "Sets the culture used to format the value; defaults to the current culture.",
            ["Date"] = "Sets the date displayed by the component.",
            ["Description"] = "Provides the rendered description content for the row.",
            ["Direction"] = "Sets the direction in which content or panels are arranged.",
            ["Dismissible"] = "Allows the user to dismiss the component.",
            ["Duration"] = "Sets how long the animation or notification remains active.",
            ["EmptyContent"] = "Provides content to display when there are no items.",
            ["ExpandedContent"] = "Provides content displayed while the item is expanded.",
            ["Extras"] = "Provides additional content alongside the main content.",
            ["Field"] = "Selects the column's default row value for display and the default sort and search value.",
            ["Fixes"] = "Lists the fixes included in the release.",
            ["FooterContent"] = "Provides content rendered in the component footer.",
            ["For"] = "Associates the component with the form control identified by this expression or id.",
            ["Format"] = "Sets the format used to display the value.",
            ["Gap"] = "Sets the spacing between child items.",
            ["Header"] = "Provides the component's header content.",
            ["HeaderActions"] = "Provides actions alongside the accordion heading.",
            ["HeaderTemplate"] = "Renders a custom header for each item.",
            ["HideExiting"] = "Hides pages after their exit transition begins.",
            ["Href"] = "Sets the destination URL for the link.",
            ["Icon"] = "Provides the icon rendered with the component.",
            ["IconOnly"] = "Shows only the icon while keeping Text as the accessible name.",
            ["IconLeft"] = "Places the icon before the component's text.",
            ["IconRight"] = "Places the icon after the component's text.",
            ["Id"] = "Sets the rendered element's id.",
            ["Index"] = "Sets the item's position in its parent collection.",
            ["InitialSize"] = "Sets the panel's initial size.",
            ["InputFirst"] = "Places the input before its label.",
            ["IsDestructive"] = "Uses the destructive-action visual treatment.",
            ["IsDisabled"] = "Disables the control and prevents user interaction.",
            ["IsIndeterminate"] = "Displays the control in its mixed or indeterminate state.",
            ["IsOptionDisabled"] = "Determines whether an individual option is disabled.",
            ["IsRowHeader"] = "Renders the column's cells as row headers.",
            ["IsTarget"] = "Marks the item as the current navigation target.",
            ["Items"] = "Provides the items rendered by the component.",
            ["Justify"] = "Controls how the content is distributed along the main axis.",
            ["Key"] = "Sets the key used to identify the item.",
            ["Label"] = "Sets the visible or accessible label for the control.",
            ["LabelContent"] = "Provides custom content for the control's label.",
            ["Level"] = "Sets the component's nesting or visual level.",
            ["LoadingContent"] = "Provides content displayed while the value is loading.",
            ["Log"] = "Provides the event entries displayed by the component.",
            ["Major"] = "Sets the major version number shown in the release version.",
            ["Marker"] = "Provides the marker rendered alongside the item.",
            ["MaxHeight"] = "Sets the maximum height of the component.",
            ["MaxSize"] = "Sets the maximum size allowed for the panel.",
            ["MaxVisible"] = "Sets the maximum number of items shown before collapsing the remainder.",
            ["MaxVisibleItems"] = "Sets the maximum number of items shown before collapsing the remainder.",
            ["Messages"] = "Provides validation or status messages to display.",
            ["Minor"] = "Sets the minor version number shown in the release version.",
            ["MinSize"] = "Sets the minimum size allowed for the panel.",
            ["New"] = "Lists the new features included in the release.",
            ["NoScroll"] = "Disables scrolling on the page container.",
            ["Notification"] = "Provides the notification displayed by the component.",
            ["OnAnimationComplete"] = "Runs when the animation finishes.",
            ["OnClick"] = "Runs when the user activates the control.",
            ["OnDismiss"] = "Runs when the user dismisses the component.",
            ["Open"] = "Controls whether the component is open.",
            ["OpenChanged"] = "Notifies the parent when the open state changes.",
            ["Options"] = "Provides the choices available to the user.",
            ["Overview"] = "Provides the release overview text.",
            ["Patch"] = "Sets the patch version number shown in the release version.",
            ["Pinnable"] = "Enables pinning and moving interactive tooltip content.",
            ["Placement"] = "Sets where the component is placed relative to its trigger or container.",
            ["Property"] = "Selects the data property used by the component.",
            ["Rel"] = "Sets the relationship attribute for the link.",
            ["Resize"] = "Sets the permitted resize direction while the tooltip is pinned.",
            ["Reverse"] = "Reverses the order of the content.",
            ["Searchable"] = "Allows the user to search the available options.",
            ["SearchLabel"] = "Sets the accessible label for the search input.",
            ["SearchSelector"] = "Selects the value used to search each item.",
            ["SearchTextSelector"] = "Selects the text used to search each item.",
            ["SelectedId"] = "Identifies the currently selected item.",
            ["SelectedIdChanged"] = "Notifies the parent when the selected item changes.",
            ["SelectedItems"] = "Provides the currently selected items.",
            ["SelectedItemsChanged"] = "Notifies the parent when the selected items change.",
            ["SelectionMode"] = "Sets how items can be selected.",
            ["Severity"] = "Sets the severity represented by the component.",
            ["Size"] = "Sets the component's size.",
            ["Sizes"] = "Provides the available panel sizes.",
            ["SizesChanged"] = "Notifies the parent when panel sizes change.",
            ["Sort"] = "Controls the current sort direction.",
            ["Sortable"] = "Allows the column to be sorted.",
            ["SortChanged"] = "Notifies the parent when the sort direction changes.",
            ["SortKey"] = "Identifies the current sort key.",
            ["SortSelector"] = "Selects the value used to sort each item.",
            ["Source"] = "Sets the source rendered by the component.",
            ["Stagger"] = "Sets the delay between sequential animation items.",
            ["Striped"] = "Controls alternating row backgrounds, which are enabled by default.",
            ["Subtitle"] = "Provides supporting text beneath the title.",
            ["Term"] = "Provides the rendered term content for the row.",
            ["Tags"] = "Provides the tags associated with the item.",
            ["Target"] = "Sets the browsing context used for the link.",
            ["Text"] = "Sets the text displayed by the component.",
            ["Title"] = "Sets the component's title.",
            ["TooltipContent"] = "Provides custom tooltip content instead of Text.",
            ["Type"] = "Sets the semantic or input type of the component.",
            ["Value"] = "Sets the current value controlled by the parent.",
            ["ValueChanged"] = "Notifies the parent when the value changes.",
            ["Version"] = "Provides the complete release version text, overriding Major, Minor, and Patch.",
            ["Values"] = "Sets the currently selected values.",
            ["ValuesChanged"] = "Notifies the parent when the selected values change.",
            ["Variant"] = "Sets the component's visual variant.",
            ["Width"] = "Sets the component's width.",
            ["Wrap"] = "Allows items to wrap onto another line."
        };

    public static bool TryFor(string href, out ComponentParameterPage? page)
    {
        ComponentNavigationGroup? group = ComponentNavigation.Groups.SingleOrDefault(
            candidate => candidate.Components.Any(component =>
                string.Equals(component.Href, href, StringComparison.OrdinalIgnoreCase)));

        if (group is null)
        {
            page = null;
            return false;
        }

        ComponentNavigationItem? component = ComponentNavigation.Examples(group).SingleOrDefault(
            candidate => string.Equals(candidate.Href, href, StringComparison.OrdinalIgnoreCase));

        if (component is null)
        {
            page = null;
            return false;
        }

        IReadOnlyList<ComponentParameterComponent> components = ComponentsFor(component.Href);
        IReadOnlyList<ComponentExamplePage> examples = ExamplesFor(component.Href);
        IReadOnlyList<ComponentParameterSection> sections = components
            .Select(parameterComponent => new ComponentParameterSection(
                parameterComponent.Name,
                ParameterRowsFor(parameterComponent, component.Href)))
            .ToArray();

        page = new(component.Href, component.Name, component.Description, sections, examples);
        return true;
    }

    private static IReadOnlyList<ComponentParameterDocumentation> ParameterRowsFor(
        ComponentParameterComponent component,
        string pageHref)
    {
        PropertyInfo[] declaredParameters = component.ComponentType
            .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);
        bool hasPluralValueParameter = declaredParameters.Any(property =>
            property.Name == "Values" && property.GetCustomAttribute<ParameterAttribute>(inherit: true) is not null);
        PropertyInfo[] parameters = component.ComponentType
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.GetCustomAttribute<ParameterAttribute>(inherit: true) is not null)
            .Where(property => property.Name is not ("ValueExpression" or "ValuesExpression"))
            .Where(property => !hasPluralValueParameter || property.Name is not ("Value" or "ValueChanged"))
            .ToArray();

        var nullabilityContext = new NullabilityInfoContext();
        return parameters.Select(property => new ComponentParameterDocumentation(
            component.Name,
            property.Name,
            TypeNameFor(property.PropertyType, nullabilityContext.Create(property)),
            property.GetCustomAttribute<EditorRequiredAttribute>(inherit: true) is not null,
            (component.Name, property.Name) switch
            {
                ("Tab", "Id") => "Identifies the tab with a unique enum value.",
                ("Heading", "Level") => "Overrides the scoped level; defaults to level 1 outside a scope.",
                ("HeadingScope", "Level") => "Sets the scoped heading level from 1 to 6; defaults to one level below the parent scope.",
                _ => DescriptionFor(property.Name)
            },
            ParameterExampleIds.TryGetValue((component.Name, property.Name), out string? exampleId)
                ? ComponentNavigation.ToBaseRelativeHref($"{pageHref}#{exampleId}")
                : null)).ToArray();
    }

    private static string TypeNameFor(Type type, NullabilityInfo? nullabilityInfo)
    {
        Type? nullableType = Nullable.GetUnderlyingType(type);
        if (nullableType is not null)
        {
            return $"{TypeNameFor(nullableType, nullabilityInfo?.GenericTypeArguments.FirstOrDefault())}?";
        }

        string nullableSuffix = !type.IsValueType && !type.IsGenericParameter && nullabilityInfo?.ReadState == NullabilityState.Nullable
            ? "?"
            : string.Empty;

        if (type.IsArray)
        {
            return $"{TypeNameFor(type.GetElementType()!, nullabilityInfo?.ElementType)}[]{nullableSuffix}";
        }

        if (type.IsGenericParameter)
        {
            return type.Name + nullableSuffix;
        }

        string typeName = type.IsGenericType
            ? type.Name[..type.Name.IndexOf('`')]
            : type switch
            {
                _ when type == typeof(bool) => "bool",
                _ when type == typeof(byte) => "byte",
                _ when type == typeof(sbyte) => "sbyte",
                _ when type == typeof(short) => "short",
                _ when type == typeof(ushort) => "ushort",
                _ when type == typeof(int) => "int",
                _ when type == typeof(uint) => "uint",
                _ when type == typeof(long) => "long",
                _ when type == typeof(ulong) => "ulong",
                _ when type == typeof(nint) => "nint",
                _ when type == typeof(nuint) => "nuint",
                _ when type == typeof(char) => "char",
                _ when type == typeof(float) => "float",
                _ when type == typeof(double) => "double",
                _ when type == typeof(decimal) => "decimal",
                _ when type == typeof(string) => "string",
                _ when type == typeof(object) => "object",
                _ when type == typeof(void) => "void",
                _ => type.Name
            };

        if (type.IsGenericType)
        {
            Type[] arguments = type.GetGenericArguments();
            typeName += $"<{string.Join(", ", arguments.Select((argument, index) =>
                TypeNameFor(argument, nullabilityInfo?.GenericTypeArguments.ElementAtOrDefault(index))))}>";
        }

        return typeName + nullableSuffix;
    }

    public static IReadOnlyList<ComponentExamplePage> ExamplesFor(string href) =>
        ComponentsFor(href)
            .Select(component => component.ExampleHref)
            .Distinct(StringComparer.Ordinal)
            .Select(ComponentExamplePageCatalog.ForHref)
            .ToArray();

    public static string SourceHrefFor(string pageHref, string componentName)
    {
        string category = pageHref.Split('/')[2] switch
        {
            "actions" => "Actions",
            "animation" => "Animation",
            "core" => "Core",
            "data" => "Data",
            "documentation" => "Documentation",
            "feedback" => "Feedback",
            "forms" when componentName == "ToggleButton" => "Actions",
            "forms" => "Forms",
            "layout" => "Layout",
            "typography" => "Typography",
            "visuals" when componentName == "Shape" => "Shapes",
            "visuals" when componentName == "SvgIcon" => "Graphics",
            _ => throw new InvalidOperationException($"No source category is registered for '{pageHref}' and '{componentName}'.")
        };

        return $"https://github.com/JHunter101/beauo/blob/main/beauo.style/Components/{category}/{componentName}/{componentName}.razor";
    }

    private static IReadOnlyList<ComponentParameterComponent> ComponentsFor(string href)
    {
        string[] names = GroupedComponents.TryGetValue(href, out string[]? groupedNames)
            ? groupedNames
            : [ComponentNameFromHref(href)];

        return names.Select(name =>
        {
            Type componentType = FindComponentType(name);
            string exampleHref = SeparateExampleRoutes.TryGetValue(name, out string? separateRoute)
                ? separateRoute
                : href;
            return new ComponentParameterComponent(name, componentType, exampleHref);
        }).ToArray();
    }

    private static Type FindComponentType(string componentName)
    {
        Type[] matches = typeof(Beauo.Components.Settings.Checkbox).Assembly.GetTypes()
            .Where(type => type.Namespace?.StartsWith("Beauo.Components", StringComparison.Ordinal) == true)
            .Where(type => typeof(IComponent).IsAssignableFrom(type))
            .Where(type => string.Equals(type.Name.Split('`')[0], componentName, StringComparison.Ordinal))
            .ToArray();

        return matches.Length switch
        {
            1 => matches[0],
            0 => throw new InvalidOperationException($"No component type is registered for '{componentName}'."),
            _ => throw new InvalidOperationException($"Multiple component types are registered for '{componentName}'.")
        };
    }

    private static string ComponentNameFromHref(string href) =>
        string.Concat(href.Split('/').Last().Split('-')
            .Select(segment => char.ToUpperInvariant(segment[0]) + segment[1..]));

    private static string DescriptionFor(string parameterName) =>
        ParameterDescriptions.TryGetValue(parameterName, out string? description)
            ? description
            : throw new InvalidOperationException($"No description is registered for parameter '{parameterName}'.");
}
