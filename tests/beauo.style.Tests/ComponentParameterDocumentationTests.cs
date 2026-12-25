using System.Reflection;
using Data = Beauo.Components.Data;
using Microsoft.AspNetCore.Components;
using Web.Client.Components.Documentation;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ComponentParameterDocumentationTests
{
    [TestMethod]
    public void CheckboxGroupPageDocumentsParametersAndLinksToExamples()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");

        IRenderedComponent<App> app = context.Render<App>();

        app.WaitForAssertion(() =>
        {
            app.Find("h1").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles");
            AngleSharp.Dom.IElement[] tables = app.FindAll(".component-parameter-table").ToArray();
            tables.Length.ShouldBe(4);
            foreach (AngleSharp.Dom.IElement table in tables)
            {
                string[] componentNames = table.QuerySelectorAll("tbody code[data-component]")
                    .Select(row => row.GetAttribute("data-component")!)
                    .Distinct(StringComparer.Ordinal)
                    .ToArray();
                componentNames.Length.ShouldBe(1);
                table.QuerySelector("caption")!.TextContent.ShouldContain(componentNames[0]);
                table.QuerySelectorAll("thead th").Select(header => header.TextContent.Trim())
                    .ToArray().ShouldBe(new[] { "Parameter", "Description", "Example" });
            }

            AngleSharp.Dom.IElement checkboxTable = tables.Single(table =>
                table.QuerySelector("caption")!.TextContent.Trim() == "Checkbox parameters");
            AngleSharp.Dom.IElement disabledRow = checkboxTable.QuerySelector("tbody code[data-parameter='IsDisabled']")!.Closest("tr")!;
            AngleSharp.Dom.IElement[] optionalTags = disabledRow.QuerySelectorAll("td:first-child .tag").ToArray();
            optionalTags.Select(tag => tag.TextContent.Trim()).ToArray().ShouldBe(new[] { "Optional" });
            optionalTags[0].ClassList.Contains("bg-color-grey").ShouldBeTrue();
            disabledRow.QuerySelector("td:first-child code.parameter-type")!.TextContent.Trim().ShouldBe("bool");
            disabledRow.QuerySelector("td:nth-child(2)")!.TextContent.Trim().ShouldNotBeNullOrWhiteSpace();
            string href = disabledRow.QuerySelector("td:nth-child(3) a")!.GetAttribute("href")!;
            href.ShouldBe("components/forms/checkbox#checkbox-states");

            AngleSharp.Dom.IElement groupTable = tables.Single(table =>
                table.QuerySelector("caption")!.TextContent.Trim() == "CheckboxGroup parameters");
            AngleSharp.Dom.IElement requiredLabelRow = groupTable.QuerySelector("tbody code[data-parameter='Label']")!.Closest("tr")!;
            AngleSharp.Dom.IElement[] requiredTags = requiredLabelRow.QuerySelectorAll("td:first-child .tag").ToArray();
            requiredTags.Select(tag => tag.TextContent.Trim()).ToArray().ShouldBe(new[] { "Required" });
            requiredTags[0].ClassList.Contains("bg-color-green").ShouldBeTrue();
            requiredLabelRow.QuerySelector("td:first-child code.parameter-type")!.TextContent.Trim().ShouldBe("string");
            requiredLabelRow.QuerySelector("td:first-child code[data-parameter='Label']")!.TextContent.Trim().ShouldBe("Label");
            app.Find($"#{href[(href.IndexOf('#') + 1)..]}").ShouldNotBeNull();
        });
    }

    [TestMethod]
    public void DescriptionListReferenceDocumentsSemanticComposition()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.AddBeauoDialogs();
        context.Services.AddBeauoDrawers();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/typography/description-list");

        IRenderedComponent<App> app = context.Render<App>();

        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("DescriptionList"));
        string[] componentNames = ["DescriptionList", "DescriptionListItem"];
        foreach (string componentName in componentNames)
        {
            AngleSharp.Dom.IElement table = app.Find($".component-parameter-table[aria-label='{componentName} parameters']");
            AngleSharp.Dom.IElement sourceLink = table.Closest("section.panel")!.QuerySelector(".panel-header a")!;
            sourceLink.GetAttribute("href")!.ShouldContain($"/{componentName}/{componentName}.razor");
        }

        app.Find(".component-parameter-table[aria-label='DescriptionListItem parameters'] code[data-parameter='Term']").ShouldNotBeNull();
        app.Find(".component-parameter-table[aria-label='DescriptionListItem parameters'] code[data-parameter='Description']").ShouldNotBeNull();
        app.Find("#description-list-composition dl").QuerySelectorAll("dt").Length.ShouldBe(2);
        app.Find("#description-list-composition dl").QuerySelectorAll("dd").Length.ShouldBe(2);
        app.Find("#description-list-composition dl").Children.Select(row => row.TagName).ShouldBe(["DIV", "DIV"]);
        app.Find("#description-list-composition dl").TextContent.ShouldContain("2026-07-19");
    }

    [TestMethod]
    public void FormBindingExpressionParametersAreNotShownAsComponentOptions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");

        IRenderedComponent<App> app = context.Render<App>();

        app.FindAll("code[data-parameter='ValueExpression']").ShouldBeEmpty();
        app.FindAll("code[data-parameter='ValuesExpression']").ShouldBeEmpty();
        app.Find("code[data-component='Checkbox'][data-parameter='Value']").ShouldNotBeNull();
        app.Find("code[data-component='Checkbox'][data-parameter='ValueChanged']").ShouldNotBeNull();
        app.FindAll("code[data-component='CheckboxGroup'][data-parameter='Value']").ShouldBeEmpty();
        app.FindAll("code[data-component='CheckboxGroup'][data-parameter='ValueChanged']").ShouldBeEmpty();
        app.Find("code[data-component='CheckboxGroup'][data-parameter='Values']").ShouldNotBeNull();
        app.Find("code[data-component='CheckboxGroup'][data-parameter='ValuesChanged']").ShouldNotBeNull();
    }

    [TestMethod]
    public void GenericAndNullableParameterTypesAreReadable()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/data/data-table");

        IRenderedComponent<App> app = context.Render<App>();
        app.Find("code[data-component='DataTableColumn'][data-parameter='CellTemplate']")
            .Closest("tr")!.QuerySelector("td:first-child code.parameter-type")!.TextContent.Trim()
            .ShouldBe("RenderFragment<TItem>?");
        app.Find("code[data-component='DataTableColumn'][data-parameter='Field']")
            .Closest("tr")!.QuerySelector("td:first-child code.parameter-type")!.TextContent.Trim()
            .ShouldBe("Func<TItem, object?>?");
    }

    [TestMethod]
    public void ComponentParameterTablesUseDataTableComponents()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");

        IRenderedComponent<App> app = context.Render<App>();

        app.FindComponents<Data.DataTable<ComponentParameterDocumentation>>().Count.ShouldBe(4);
        app.FindAll(".component-parameter-table .data-table")
            .ShouldAllBe(table => table.GetAttribute("data-striped") == "false");
    }

    [TestMethod]
    public void SourceLinkRemainsAvailableInAccordionHeaderWhenCollapsed()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");

        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement button = app.Find("section.docs-content-section button[aria-controls]");
        string panelId = button.GetAttribute("aria-controls")!;
        AngleSharp.Dom.IElement header = button.Closest(".panel-header")!;
        AngleSharp.Dom.IElement link = header.QuerySelector("a")!;
        link.ShouldNotBeNull();
        link.GetAttribute("href").ShouldBe("https://github.com/JHunter101/beauo/blob/main/beauo.style/Components/Forms/Checkbox/Checkbox.razor");
        button.QuerySelector("a").ShouldBeNull();
        button.GetAttribute("aria-expanded").ShouldBe("false");
        button.Click();
        app.Find($"button[aria-controls='{panelId}']").GetAttribute("aria-expanded").ShouldBe("true");
        button.Click();
        app.Find($"button[aria-controls='{panelId}']").GetAttribute("aria-expanded").ShouldBe("false");
        header.QuerySelector("a")!.GetAttribute("href").ShouldBe(link.GetAttribute("href"));
        app.Find($"#{panelId} caption .visually-hidden").TextContent.Trim().ShouldBe("Checkbox parameters");
    }

    [TestMethod]
    public void AccordionParameterTableOmitsInternalStateAndUnavailableOptions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/accordion");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Accordion"));

        app.FindAll("code[data-component='Accordion'][data-parameter='IsExpanded']").ShouldBeEmpty();
        app.FindAll("code[data-component='Accordion'][data-parameter='IsExpandedChanged']").ShouldBeEmpty();
        app.FindAll("code[data-component='Accordion'][data-parameter='IsDisabled']").ShouldBeEmpty();
        app.FindAll("code[data-component='Accordion'][data-parameter='HeadingLevel']").ShouldBeEmpty();
    }

    [TestMethod]
    public void ComponentParameterTablesCanBeCollapsedIndependently()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");

        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement[] buttons = app.Find("section.docs-content-section")
            .QuerySelectorAll("button[aria-controls]").ToArray();
        buttons.Length.ShouldBe(4);
        buttons.Select(button => button.TextContent.Trim()).ToArray()
            .ShouldBe(new[] { "Checkbox parameters", "CheckboxGroup parameters", "Switch parameters", "ToggleButton parameters" });
        buttons.ShouldAllBe(button => button.GetAttribute("aria-expanded") == "false");

        string panelId = buttons[0].GetAttribute("aria-controls")!;
        app.Find($"#{panelId} .component-parameter-table caption").TextContent.Trim().ShouldBe("Checkbox parameters");
        app.Find($"#{panelId}").HasAttribute("inert").ShouldBeTrue();
        buttons[0].Click();

        app.Find($"button[aria-controls='{panelId}']").GetAttribute("aria-expanded").ShouldBe("true");
        app.Find($"#{panelId}").HasAttribute("inert").ShouldBeFalse();
        app.Find("section.docs-content-section").QuerySelectorAll("button[aria-controls]")[1]
            .GetAttribute("aria-expanded").ShouldBe("false");

        app.Find($"button[aria-controls='{panelId}']").Click();
        app.Find($"button[aria-controls='{panelId}']").GetAttribute("aria-expanded").ShouldBe("false");
        app.Find($"#{panelId}").HasAttribute("inert").ShouldBeTrue();
        app.Find($"#{panelId} code[data-parameter='IsDisabled']").ShouldNotBeNull();
    }

    [TestMethod]
    public void ComponentHeadersLinkToTheirOwnGitHubSources()
    {
        var expected = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Checkbox"] = "Forms/Checkbox/Checkbox.razor",
            ["CheckboxGroup"] = "Forms/CheckboxGroup/CheckboxGroup.razor",
            ["ButtonGroup"] = "Forms/ButtonGroup/ButtonGroup.razor",
            ["Shape"] = "Shapes/Shape/Shape.razor",
            ["SvgIcon"] = "Graphics/SvgIcon/SvgIcon.razor"
        };
        DirectoryInfo? root = new(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "beauo.slnx")))
        {
            root = root.Parent;
        }

        root.ShouldNotBeNull();

        foreach (ComponentNavigationGroup group in ComponentNavigation.Groups)
        {
            foreach (ComponentNavigationItem component in ComponentNavigation.Examples(group))
            {
                using var context = new BunitContext();
                context.JSInterop.Mode = JSRuntimeMode.Loose;
                context.Services.AddBeauoToasts();
                context.Services.AddBeauoDialogs();
                context.Services.AddBeauoDrawers();
                context.Services.GetRequiredService<NavigationManager>().NavigateTo(component.Href);
                IRenderedComponent<App> app = context.Render<App>();

                foreach (AngleSharp.Dom.IElement table in app.FindAll(".component-parameter-table"))
                {
                    string name = table.GetAttribute("aria-label")![..^" parameters".Length];
                    AngleSharp.Dom.IElement link = table.Closest("section.panel")!.QuerySelector(".panel-header a")!;
                    link.ShouldNotBeNull();
                    link.GetAttribute("aria-label").ShouldBe($"View {name} source on GitHub");
                    string href = link.GetAttribute("href")!;
                    const string PREFIX = "https://github.com/JHunter101/beauo/blob/main/beauo.style/Components/";
                    href.ShouldStartWith(PREFIX);
                    string source = href[PREFIX.Length..];
                    Path.GetFileName(source).ShouldBe($"{name}.razor");
                    File.Exists(Path.Combine(root.FullName, "beauo.style", "Components", source.Replace('/', Path.DirectorySeparatorChar)))
                        .ShouldBeTrue($"Source for {name} was not found: {source}");
                    if (expected.TryGetValue(name, out string? expectedSource))
                    {
                        source.ShouldBe(expectedSource);
                        expected.Remove(name);
                    }
                }
            }
        }

        expected.ShouldBeEmpty();
    }

    [TestMethod]
    public void EveryComponentGroupPageDocumentsParametersAndOnlyLinksToLiveExamples()
    {
        foreach (ComponentNavigationGroup group in ComponentNavigation.Groups)
        {
            foreach (ComponentNavigationItem component in ComponentNavigation.Examples(group))
            {
                using var context = new BunitContext();
                context.JSInterop.Mode = JSRuntimeMode.Loose;
                context.Services.AddBeauoToasts();
                context.Services.AddBeauoDialogs();
                context.Services.AddBeauoDrawers();
                context.Services.GetRequiredService<NavigationManager>().NavigateTo(component.Href);

                IRenderedComponent<App> app = context.Render<App>();

                app.WaitForAssertion(() =>
                {
                    AngleSharp.Dom.IElement[] tables = app.FindAll(".component-parameter-table").ToArray();
                    tables.Length.ShouldBeGreaterThan(0);

                    foreach (AngleSharp.Dom.IElement table in tables)
                    {
                        AngleSharp.Dom.IElement[] rows = table.QuerySelectorAll("tbody tr").ToArray();
                        if (rows.Length == 0)
                        {
                            table.TextContent.Trim().ShouldBe("This component has no public parameters.");
                            table.QuerySelector("table").ShouldBeNull();
                            continue;
                        }

                        foreach (AngleSharp.Dom.IElement row in rows)
                        {
                            AngleSharp.Dom.IElement[] tags = row.QuerySelectorAll("td:first-child .tag").ToArray();
                            tags.Length.ShouldBe(1);
                            tags[0].TextContent.Trim().ShouldBeOneOf("Required", "Optional");
                            row.QuerySelector("td:first-child code.parameter-type")!.TextContent.Trim().ShouldNotBeNullOrWhiteSpace();
                            row.QuerySelector("td:nth-child(2)")!.TextContent.Trim().ShouldNotBeNullOrWhiteSpace();
                            AngleSharp.Dom.IElement exampleCell = row.QuerySelector("td:nth-child(3)")!;
                            AngleSharp.Dom.IElement? link = exampleCell.QuerySelector("a");
                            if (link is null)
                            {
                                exampleCell.TextContent.Trim().ShouldBe("No example available");
                                continue;
                            }

                            string href = link.GetAttribute("href")!;
                            int fragmentIndex = href.IndexOf('#');
                            fragmentIndex.ShouldBeGreaterThan(-1);
                            href[..fragmentIndex].ShouldBe(ComponentNavigation.ToBaseRelativeHref(component.Href));
                            app.Find($"#{href[(fragmentIndex + 1)..]}").ShouldNotBeNull();
                        }
                    }
                });
            }
        }
    }

    [TestMethod]
    public void ComponentWithoutParametersShowsAnEmptyStateInsteadOfAFakeParameter()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/core/beauo-page-not-found");

        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement tableRegion = app.Find(".component-parameter-table");

        tableRegion.TextContent.Trim().ShouldBe("This component has no public parameters.");
        tableRegion.QuerySelector("table").ShouldBeNull();
        tableRegion.QuerySelector("code[data-parameter]").ShouldBeNull();
    }

    [TestMethod]
    public void ParameterTablesCoverEveryPublicParameterForTheirGroupedComponents()
    {
        Type[] componentTypes = typeof(Beauo.Components.Settings.Checkbox).Assembly.GetTypes()
            .Where(type => type.Namespace?.StartsWith("Beauo.Components", StringComparison.Ordinal) == true)
            .Where(type => typeof(IComponent).IsAssignableFrom(type))
            .ToArray();

        foreach (ComponentNavigationGroup group in ComponentNavigation.Groups)
        {
            foreach (ComponentNavigationItem component in ComponentNavigation.Examples(group))
            {
                using var context = new BunitContext();
                context.JSInterop.Mode = JSRuntimeMode.Loose;
                context.Services.AddBeauoToasts();
                context.Services.AddBeauoDialogs();
                context.Services.AddBeauoDrawers();
                context.Services.GetRequiredService<NavigationManager>().NavigateTo(component.Href);
                IRenderedComponent<App> app = context.Render<App>();
                AngleSharp.Dom.IElement[] tables = app.FindAll(".component-parameter-table").ToArray();

                foreach (AngleSharp.Dom.IElement table in tables)
                {
                    string[] componentNames = table.QuerySelectorAll("tbody code[data-component]")
                        .Select(row => row.GetAttribute("data-component")!)
                        .Distinct(StringComparer.Ordinal)
                        .ToArray();
                    if (componentNames.Length == 0)
                    {
                        table.QuerySelector("table").ShouldBeNull();
                        table.TextContent.Trim().ShouldBe("This component has no public parameters.");
                        continue;
                    }

                    componentNames.Length.ShouldBe(1);
                    string componentName = componentNames[0];
                    Type type = componentTypes.Single(candidate =>
                        string.Equals(candidate.Name.Split('`')[0], componentName, StringComparison.Ordinal));
                    bool hasPluralValueParameter = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                        .Any(property => property.Name == "Values" && property.GetCustomAttribute<ParameterAttribute>(inherit: true) is not null);
                    PropertyInfo[] expectedProperties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                        .Where(property => property.GetCustomAttribute<ParameterAttribute>(inherit: true) is not null)
                        .Where(property => property.Name is not ("ValueExpression" or "ValuesExpression"))
                        .Where(property => !hasPluralValueParameter || property.Name is not ("Value" or "ValueChanged"))
                        .ToArray();
                    string[] expected = expectedProperties
                        .Select(property => property.Name)
                        .OrderBy(name => name, StringComparer.Ordinal)
                        .ToArray();
                    string[] actual = table.QuerySelectorAll("tbody code[data-parameter]")
                        .Select(cell => cell.GetAttribute("data-parameter")!)
                        .OrderBy(name => name, StringComparer.Ordinal)
                        .ToArray();

                    actual.ShouldBe(expected);
                    foreach (AngleSharp.Dom.IElement row in table.QuerySelectorAll("tbody tr"))
                    {
                        string name = row.QuerySelector("code[data-parameter]")!.GetAttribute("data-parameter")!;
                        PropertyInfo property = expectedProperties.Single(candidate => candidate.Name == name);
                        AngleSharp.Dom.IElement[] tags = row.QuerySelectorAll("td:first-child .tag").ToArray();
                        tags.Length.ShouldBe(1);
                        tags[0].TextContent.Trim()
                            .ShouldBe(property.GetCustomAttribute<EditorRequiredAttribute>(inherit: true) is null ? "Optional" : "Required");
                        row.QuerySelector("td:first-child code.parameter-type")!.TextContent.Trim().ShouldNotBeNullOrWhiteSpace();
                    }
                }
            }
        }
    }

    [TestMethod]
    public void ParameterDescriptionsExplainReleaseAndDataTableColumnSemantics()
    {
        using (var context = new BunitContext())
        {
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            context.Services.AddBeauoToasts();
            context.Services.GetRequiredService<NavigationManager>()
                .NavigateTo("/components/documentation/release-notes-timeline");

            IRenderedComponent<App> app = context.Render<App>();
            app.Find("code[data-component='Release'][data-parameter='Changed']")
                .Closest("tr")!.QuerySelector("td:nth-child(2)")!.TextContent.ShouldContain("What's Changed");
            app.Find("code[data-component='Release'][data-parameter='Major']")
                .Closest("tr")!.QuerySelector("td:nth-child(2)")!.TextContent.ShouldContain("major version number");
            app.Find("code[data-component='Release'][data-parameter='Minor']")
                .Closest("tr")!.QuerySelector("td:nth-child(2)")!.TextContent.ShouldContain("minor version number");
            app.Find("code[data-component='Release'][data-parameter='Patch']")
                .Closest("tr")!.QuerySelector("td:nth-child(2)")!.TextContent.ShouldContain("patch version number");
        }

        using (var context = new BunitContext())
        {
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            context.Services.AddBeauoToasts();
            context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/data/data-table");

            IRenderedComponent<App> app = context.Render<App>();
            app.Find("code[data-component='DataTableColumn'][data-parameter='Field']")
                .Closest("tr")!.QuerySelector("td:nth-child(2)")!.TextContent.ShouldContain("default sort and search value");
        }
    }

    [TestMethod]
    public void StripedParameterLinksToUnstripedDataTableExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/data/data-table");

        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement row = app.Find("code[data-component='DataTable'][data-parameter='Striped']").ParentElement!.ParentElement!;
        row.QuerySelector("a")!.GetAttribute("href").ShouldBe("components/data/data-table#data-table-unstriped");
        app.Find("#data-table-unstriped .component-example-demo .data-table").GetAttribute("data-striped").ShouldBe("false");
        app.Find("#data-table-unstriped pre code").TextContent.ShouldContain("Striped=\"false\"");
        app.Find("#data-table-team dl dt").TextContent.Trim().ShouldBe("Selected rows");
        app.Find("#data-table-team dl dd").TextContent.Trim().ShouldBe("0");
    }

    [TestMethod]
    public void ParameterWithoutDemonstratingExampleHasNoLink()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/data/data-table");

        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement parameterRow = app.Find("code[data-component='DataTableColumn'][data-parameter='HeaderTemplate']").Closest("tr")!;
        AngleSharp.Dom.IElement exampleCell = parameterRow.QuerySelector("td:nth-child(3)")!;

        exampleCell.TextContent.Trim().ShouldBe("No example available");
        exampleCell.QuerySelector("a").ShouldBeNull();
    }

    [TestMethod]
    public void ComponentGroupRouteLookupIsCaseInsensitive()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/Forms/Checkbox");

        IRenderedComponent<App> app = context.Render<App>();

        app.WaitForAssertion(() =>
            app.Find("h1").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles"));
    }
}
