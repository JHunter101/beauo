using System.Text.Json;
using Data = Beauo.Components.Data;
using Settings = Beauo.Components.Settings;
using Web.Client.Components.Documentation;
using Web.Client.Layout;
using Web.Client.Pages.Components;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class DocumentationSiteTests
{
    [TestMethod]
    public void SidebarUsesAnAccessibleMobileToggleAndNonNavigableGroupHeadings()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();
        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>();
        AngleSharp.Dom.IElement toggle = layout.Find("button[aria-controls='docs-navigation-links']");
        toggle.GetAttribute("aria-expanded").ShouldBe("false");
        layout.Find("nav#docs-navigation-links a[href='getting-started']").ShouldNotBeNull();
        AngleSharp.Dom.IElement navigation = layout.Find("nav#docs-navigation-links");
        AngleSharp.Dom.IElement[] headingElements = navigation.QuerySelectorAll(".docs-nav-heading").ToArray();
        string[] headings = headingElements.Select(heading => heading.TextContent.Trim()).ToArray();
        headings.ShouldNotContain("Components");
        headings.ShouldContain("Actions");
        headings.ShouldNotContain("Services");
        headingElements.All(heading => heading.TagName == "SPAN").ShouldBeTrue();
        navigation.QuerySelector("a[href='services/toast-service']").ShouldBeNull();
        navigation.QuerySelector("a[href='releases']").ShouldBeNull();
        toggle.Click();
        layout.Find("button[aria-controls='docs-navigation-links']").GetAttribute("aria-expanded").ShouldBe("true");
    }

    [TestMethod]
    public void SidebarClosesAfterFollowingAComponentExampleLink()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();
        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>();

        layout.Find("button[aria-controls='docs-navigation-links']").Click();
        layout.Find("nav a[href='components/actions/button']").Click();

        layout.Find("button[aria-controls='docs-navigation-links']")
            .GetAttribute("aria-expanded")
            .ShouldBe("false");
    }

    [TestMethod]
    public void ToastServiceInstructionsAreOnToastDemoAndNotInGettingStarted()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/toast-host");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("ToastHost and items"));
        app.Find("main").TextContent.ShouldContain("AddBeauoToasts");
        app.Find("main").TextContent.ShouldContain("Dismiss");
        app.Find("main").TextContent.ShouldContain("ToastHost");

        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/getting-started");
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Getting started"));
        app.Find("main").TextContent.ShouldNotContain("AddBeauoToasts");
        app.Find("nav a[href='services/toast-service']").ShouldBeNull();
    }

    [TestMethod]
    public void SvgCheatSheetListsBundledIconsAndIsLinkedFromSidebar()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/svg-cheat-sheet");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("SVG icon cheat sheet"));
        app.Find("nav a[href='svg-cheat-sheet']").ShouldNotBeNull();
        AngleSharp.Dom.IElement section = app.Find("section[aria-labelledby='svg-cheat-sheet-icons-heading']");
        section.GetAttribute("id").ShouldBeNull();
        app.Find("#svg-cheat-sheet-icons-heading").TextContent.Trim().ShouldBe("Bundled icons");
        AngleSharp.Dom.IElement descriptionList = section.QuerySelector("dl")!;
        descriptionList.QuerySelector("dt")!.TextContent.Trim().ShouldBe("Check");
        AngleSharp.Dom.IElement iconDescription = descriptionList.QuerySelector("dd")!;
        iconDescription.QuerySelector("img[src='_content/beauo.style/icons/check.svg'][alt='']").ShouldNotBeNull();
    }

    [TestMethod]
    public void CssTokenCheatSheetListsManifestCategoriesAndIsLinkedFromSidebar()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/css-cheat-sheet");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("CSS token cheat sheet"));
        app.Find("nav a[href='css-cheat-sheet']").TextContent.Trim().ShouldBe("CSS token cheat sheet");
        app.Find(".css-token-tabs [role='tablist'][aria-label='CSS token categories']").ShouldNotBeNull();

        AngleSharp.Dom.IElement[] tabs = app.FindAll("[role='tablist'][aria-label='CSS token categories'] [role='tab']").ToArray();
        tabs.Length.ShouldBe(7);
        tabs[0].TextContent.ShouldContain("CSS classes");
        tabs[0].GetAttribute("aria-selected").ShouldBe("true");
        tabs[4].GetAttribute("aria-selected").ShouldBe("false");
        string classesPanelId = tabs[0].GetAttribute("aria-controls")!;
        string colorsPanelId = tabs[4].GetAttribute("aria-controls")!;
        app.Find($"#{classesPanelId}").HasAttribute("hidden").ShouldBeFalse();
        app.Find($"#{colorsPanelId}").HasAttribute("hidden").ShouldBeTrue();

        tabs[4].Click();
        AngleSharp.Dom.IElement[] updatedTabs = app.FindAll("[role='tablist'][aria-label='CSS token categories'] [role='tab']").ToArray();
        updatedTabs[0].GetAttribute("aria-selected").ShouldBe("false");
        updatedTabs[4].GetAttribute("aria-selected").ShouldBe("true");
        app.Find($"#{classesPanelId}").HasAttribute("hidden").ShouldBeTrue();
        app.Find($"#{colorsPanelId}").HasAttribute("hidden").ShouldBeFalse();

        string[] categoryIds =
        [
            "css-token-classes",
            "css-token-properties",
            "css-token-variables",
            "css-token-spacing-sizes",
            "css-token-colors",
            "css-token-semantic-colors",
            "css-token-utility-prefixes"
        ];
        string[] manifestCategoryNames =
        [
            "classes",
            "properties",
            "variables",
            "spacingSizes",
            "colors",
            "semanticColors",
            "utilityPrefixes"
        ];

        using Stream manifestStream = typeof(App).Assembly.GetManifestResourceStream("Web.Client.DesignTokens.tokens.json")
            ?? throw new InvalidOperationException("The CSS design-token manifest resource is missing.");
        using JsonDocument manifest = JsonDocument.Parse(manifestStream);
        manifest.RootElement.EnumerateObject()
            .Select(property => property.Name)
            .ToHashSet(StringComparer.Ordinal)
            .SetEquals(manifestCategoryNames)
            .ShouldBeTrue();

        for (int index = 0; index < categoryIds.Length; index++)
        {
            JsonElement tokens = manifest.RootElement.GetProperty(manifestCategoryNames[index]);
            AngleSharp.Dom.IElement[] rows = app.FindAll($"#{categoryIds[index]} tbody tr").ToArray();
            rows.Length.ShouldBe(tokens.GetArrayLength());

            int rowIndex = 0;
            foreach (JsonElement token in tokens.EnumerateArray())
            {
                string name = token.TryGetProperty("type", out JsonElement type)
                    ? $"{type.GetString()}.{token.GetProperty("member").GetString()}"
                    : token.TryGetProperty("member", out JsonElement member)
                        ? member.GetString() ?? throw new InvalidOperationException("Token member is missing.")
                        : token.GetProperty("name").GetString() ?? throw new InvalidOperationException("Token name is missing.");
                string rowText = rows[rowIndex].TextContent;
                rowText.ShouldContain(name);

                foreach (JsonProperty property in token.EnumerateObject())
                {
                    if (property.Name is "type" or "member" or "name" or "styleProperty")
                    {
                        continue;
                    }

                    string expectedValue = property.Name == "styleValue"
                        ? $"{token.GetProperty("styleProperty").GetString()}: {property.Value.GetString()}"
                        : property.Value.ValueKind == JsonValueKind.Array
                            ? string.Join(", ", property.Value.EnumerateArray().Select(value => value.ToString()))
                            : property.Value.ToString();
                    rowText.ShouldContain(expectedValue);
                }

                if (manifestCategoryNames[index] == "colors")
                {
                    AngleSharp.Dom.IElement swatch = rows[rowIndex].QuerySelector("[data-color-name]")
                        ?? throw new InvalidOperationException("A palette color is missing its swatch.");
                    swatch.GetAttribute("data-color-name").ShouldBe(name);
                    string rgb = string.Join(", ", token.GetProperty("rgb").EnumerateArray().Select(value => value.ToString()));
                    (swatch.GetAttribute("style") ?? string.Empty).ShouldContain($"rgb({rgb})");
                }

                rowIndex++;
            }
        }

        string classes = app.Find("#css-token-classes").TextContent;
        classes.ShouldContain("GapClass.Tiny");
        classes.ShouldContain("gap-4x");
        classes.ShouldContain("AlignItemsClass.Center");
        classes.ShouldContain("align-items: center");
    }

    [TestMethod]
    public void StylingReferenceExplainsGeneratedTokenValues()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/styling");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Styling and design tokens"));

        app.Find("#css-class-builder dl dt").TextContent.Trim().ShouldBe("Generated class string");
        app.Find("#css-class-builder dl dd code").TextContent.ShouldContain("bg-color-blue");
        app.Find("#css-style-builder dl dt").TextContent.Trim().ShouldBe("Generated declaration");
        app.Find("#css-style-builder dl dd code").TextContent.ShouldContain("width");
    }

    [TestMethod]
    public void ComponentGroupMarkupOmitsClassesWithoutStylesOrNavigation()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles"));
        app.FindAll(".component-group-parameter-tables, .component-group-examples, .component-group-example")
            .ShouldBeEmpty();
    }

    [TestMethod]
    public void NamedCheckIconRendersTheBundledAsset()
    {
        using var context = new BunitContext();
        IRenderedComponent<SvgIcon> icon = context.Render<SvgIcon>(parameters => parameters
            .Add(component => component.Source, Beauo.Components.SvgIcon.Check));

        icon.Find("img").GetAttribute("src").ShouldBe("_content/beauo.style/icons/check.svg");
    }

    [TestMethod]
    public void SidebarGroupsCompositeComponentsUnderOneExample()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();
        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>();
        AngleSharp.Dom.IElement navigation = layout.Find("nav[aria-label='Documentation']");
        navigation.QuerySelector("a[href='components/layout/tabs']").ShouldNotBeNull();
        navigation.QuerySelector("a[href='components/layout/tab']").ShouldBeNull();
        navigation.QuerySelector("a[href='components/layout/timeline']").ShouldNotBeNull();
        navigation.QuerySelector("a[href='components/layout/timeline-item']").ShouldBeNull();
        navigation.QuerySelector("a[href='components/data/data-table']").ShouldNotBeNull();
        navigation.QuerySelector("a[href='components/data/data-table-column']").ShouldBeNull();
    }

    [TestMethod]
    public void ThemeControlSwitchesTheDocumentationAndExamplesTogether()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.JSInterop.Setup<string>("beauoTheme.getThemePreference").SetResult("light");
        context.Services.AddBeauoToasts();
        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>(parameters => parameters
            .Add(component => component.Body, builder => builder.AddContent(0, "Example")));

        layout.Find(".docs-layout").GetAttribute("data-theme").ShouldBeNull();
        layout.Find("header button[aria-label='Settings']").Click();
        layout.Find("header button[aria-label='Settings']").GetAttribute("aria-expanded").ShouldBe("true");
        layout.Find(".docs-settings-menu").ShouldNotBeNull();
        layout.Find("header input[role='switch']").Change(true);
        layout.Find(".docs-layout").GetAttribute("data-theme").ShouldBe("dark");
        layout.Find("header input[role='switch']").Change(false);
        layout.Find(".docs-layout").GetAttribute("data-theme").ShouldBeNull();
    }

    [TestMethod]
    public void ThemeDefaultsToPersistedDarkPreference()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.JSInterop.Setup<string>("beauoTheme.getThemePreference").SetResult("dark");
        context.Services.AddBeauoToasts();

        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>();

        layout.WaitForAssertion(() =>
            layout.Find(".docs-layout").GetAttribute("data-theme").ShouldBe("dark"));
    }

    [TestMethod]
    public void ThemeChoicePersistsExplicitPreference()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.JSInterop.Setup<string>("beauoTheme.getThemePreference").SetResult("light");
        context.Services.AddBeauoToasts();

        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>();
        layout.Find("header button[aria-label='Settings']").Click();
        layout.Find("header input[role='switch']").Change(true);

        context.JSInterop.VerifyInvoke("beauoTheme.setThemePreference");
    }

    [TestMethod]
    public void ReleaseHistoryIsAvailableAsDirectHeaderNavigation()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();
        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>();

        AngleSharp.Dom.IElement releaseLink = layout.Find("header a.docs-release-link[href='releases']");
        releaseLink.GetAttribute("aria-label").ShouldBe("Release history");
        releaseLink.QuerySelector("svg").ShouldNotBeNull();
        releaseLink.TextContent.Trim().ShouldBeEmpty();
        layout.FindAll("header .docs-release-dropdown").ShouldBeEmpty();
        layout.Find("header button[aria-label='Settings']").ShouldNotBeNull();
    }

    [TestMethod]
    public void LayoutProvidesAccessibleNavigationAndMainContent()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();

        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>(parameters => parameters
            .Add(component => component.Body, builder => builder.AddMarkupContent(0, "<h1>Page heading</h1>")));

        AngleSharp.Dom.IElement navigation = layout.Find("nav[aria-label='Documentation']");
        navigation.QuerySelector("a[href='./']").ShouldNotBeNull();
        layout.Find("main").TextContent.Trim().ShouldBe("Page heading");
    }

    [TestMethod]
    public void SidebarComponentLinksAreRelativeToTheApplicationBase()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();

        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>(parameters => parameters
            .Add(component => component.Body, builder => builder.AddMarkupContent(0, "<h1>Page heading</h1>")));

        AngleSharp.Dom.IElement navigation = layout.Find("nav[aria-label='Documentation']");
        AngleSharp.Dom.IElement? componentLink = navigation.QuerySelector("a[href='components/forms/input']");

        componentLink.ShouldNotBeNull();
        componentLink.GetAttribute("href").ShouldBe("components/forms/input");
        navigation.QuerySelectorAll("a[href^='/']").Length.ShouldBe(0);
    }

    [TestMethod]
    public void LayoutRendersUniqueComponentExamplesGroupedByFamily()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();

        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>(parameters => parameters
            .Add(component => component.Body, builder => builder.AddMarkupContent(0, "<h1>Page heading</h1>")));

        AngleSharp.Dom.IElement navigation = layout.Find("nav[aria-label='Documentation']");
        AngleSharp.Dom.IElement[] componentLinks = navigation.QuerySelectorAll(".docs-nav-items a").ToArray();
        string?[] componentHrefs = componentLinks.Select(link => link.GetAttribute("href")).ToArray();

        componentHrefs.Distinct().Count().ShouldBe(componentLinks.Length);
        componentHrefs.ShouldNotContain("components/feedback/toast-item");
        componentHrefs.ShouldNotContain("components/documentation/release");
        componentHrefs.ShouldContain("components/layout/resizable-panel-group");
        componentHrefs.ShouldNotContain("components/layout/resizable-panel");
        componentHrefs.ShouldNotContain("components/layout/resizable-handle");
        componentHrefs.ShouldContain("components/forms/multi-select");
        componentHrefs.ShouldContain("components/layout/breadcrumb");
        componentHrefs.ShouldContain("components/layout/scroll-area");
        componentHrefs.ShouldContain("components/layout/accordion");
        componentHrefs.ShouldNotContain("components/layout/content-panel");
        componentHrefs.ShouldNotContain("components/layout/header-panel");
        componentHrefs.ShouldNotContain("components/layout/panel-group");
        componentHrefs.ShouldContain("components/actions/button");
        componentHrefs.ShouldNotContain("components/actions/button-group");
        componentLinks.Single(link => link.GetAttribute("href") == "components/actions/button").TextContent.Trim().ShouldBe("Buttons");
        componentHrefs.ShouldNotContain("components/actions/toggle-button");
        componentHrefs.ShouldContain("components/forms/checkbox");
        componentHrefs.ShouldNotContain("components/forms/checkbox-group");
        componentHrefs.ShouldNotContain("components/forms/field");
        componentLinks.Single(link => link.GetAttribute("href") == "components/forms/checkbox").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles");
        componentHrefs.ShouldNotContain("components/forms/switch");

        componentHrefs.ShouldContain("components/forms/form-label");
        componentHrefs.ShouldContain("components/feedback/alert");
        componentHrefs.ShouldContain("components/feedback/tooltip");
        componentHrefs.ShouldContain("components/data/data-table");
        navigation.QuerySelector("a[href='components/styling']").ShouldNotBeNull();
        navigation.TextContent.ShouldContain("Actions");
    }

    [TestMethod]
    public void SidebarMarksOnlyTheCurrentComponentLinkActive()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");

        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>(parameters => parameters
            .Add(component => component.Body, builder => builder.AddMarkupContent(0, "<h1>TextInput</h1>")));
        string?[] activeComponentHrefs = layout.FindAll("nav a.active[href^='components/']")
            .Select(link => link.GetAttribute("href"))
            .ToArray();

        activeComponentHrefs.ShouldBe(new[] { "components/forms/input" });
    }

    [TestMethod]
    public void ComponentFamilyIndexHasAccessibleRowHeadings()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals");

        IRenderedComponent<App> app = context.Render<App>();
        app.FindAll(".component-family-table tbody th[scope='row']")
            .Select(header => header.TextContent.Trim()).ToArray().ShouldBe(new[] { "Shape", "SvgIcon" });
    }

    [TestMethod]
    public void VisualsFamilyPageShowsComponentRowsAndExampleLinks()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Visuals"));

        AngleSharp.Dom.IElement table = app.Find(".component-family-table");
        table.QuerySelectorAll("tbody th[scope='row']")
            .Select(row => row.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Shape", "SvgIcon" });
        table.QuerySelector("a[href='components/visuals/shape']")!.TextContent.Trim().ShouldBe("View parameters and examples");
        table.QuerySelector("a[href='components/visuals/svg-icon']")!.TextContent.Trim().ShouldBe("View parameters and examples");
    }

    [TestMethod]
    public void ComponentParameterTableLinksToLiveExamplesOnTheSamePage()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/button");

        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement row = app.Find("code[data-component='Button'][data-parameter='IsDisabled']").ParentElement!.ParentElement!;
        AngleSharp.Dom.IElement link = row.QuerySelector("a[href='components/actions/button#button-variants']")!;
        link.TextContent.Trim().ShouldBe("View example");
        app.Find("#button-variants button[disabled]").ShouldNotBeNull();
    }

    [TestMethod]
    public void DocumentationFamilyPageLinksToTheReleaseComponentGroup()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/documentation");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Releases"));

        AngleSharp.Dom.IElement row = app.Find(".component-family-table tbody tr");
        row.QuerySelector("th[scope='row']")!.TextContent.Trim().ShouldBe("Release timeline and entries");
        row.QuerySelector("td:nth-child(2)")!.TextContent.Trim().ShouldNotBeNullOrWhiteSpace();
        row.QuerySelector("a[href='components/documentation/release-notes-timeline']")!.TextContent.Trim().ShouldBe("View parameters and examples");
        app.FindAll("section[aria-label*='live examples'] > div[id]").ShouldBeEmpty();
    }

    [TestMethod]
    public void FamilyPagesListComponentGroupsAndLinkToTheirDocumentation()
    {
        (string Route, string ExpectedRow)[] families =
        [
            ("/components/actions", "Buttons"),
            ("/components/animation", "FlipWrapper"),
            ("/components/core", "BeauoPage"),
            ("/components/data", "DataTable and columns"),
            ("/components/documentation", "Release timeline and entries"),
            ("/components/feedback", "ActionLog"),
            ("/components/forms", "Checkboxes, switches and toggles"),
            ("/components/layout", "Accordion"),
            ("/components/typography", "DateTimeText"),
            ("/components/visuals", "Shape")
        ];

        foreach ((string route, string expectedRow) in families)
        {
            using var context = new BunitContext();
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            context.Services.AddBeauoToasts();
            context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
            IRenderedComponent<App> app = context.Render<App>();
            AngleSharp.Dom.IElement table = app.Find(".component-family-table");
            table.QuerySelectorAll("thead th").Select(header => header.TextContent.Trim())
                .ToArray().ShouldBe(new[] { "Component", "Description", "Documentation" });

            AngleSharp.Dom.IElement[] rows = table.QuerySelectorAll("tbody tr").ToArray();
            rows.Length.ShouldBeGreaterThan(0);
            rows.Any(row => row.QuerySelector("th[scope='row']")?.TextContent.Trim() == expectedRow).ShouldBeTrue();
            foreach (AngleSharp.Dom.IElement row in rows)
            {
                row.QuerySelector("td:nth-child(2)")?.TextContent.Trim().ShouldNotBeNullOrWhiteSpace();
                AngleSharp.Dom.IElement? link = row.QuerySelector("td:nth-child(3) a");
                link?.TextContent.Trim().ShouldBe("View parameters and examples");
                string href = link?.GetAttribute("href") ?? string.Empty;
                href.StartsWith("components/").ShouldBeTrue();
                href.ShouldNotContain("#");
            }

            app.FindAll("section[aria-label*='live examples'] > div[id]").ShouldBeEmpty();
        }
    }

    [TestMethod]
    public void FamilyPagePreservesAdditionalLinks()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback");

        IRenderedComponent<App> app = context.Render<App>();
        app.Find(".component-family-table").ShouldNotBeNull();
        app.Find("a[href='feedback-demo']").TextContent.Trim().ShouldBe("Combined interactive feedback demo");
    }

    [TestMethod]
    public void FamilyPagesGroupRelatedComponents()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout");
        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement layoutTable = app.Find(".component-family-table");
        string[] layoutRows = layoutTable.QuerySelectorAll("tbody th[scope='row']")
            .Select(row => row.TextContent.Trim()).ToArray();
        layoutRows.ShouldContain("Tabs and Tab");
        layoutRows.ShouldContain("Timeline and TimelineItem");
        layoutRows.ShouldNotContain("Tab");
        layoutRows.ShouldNotContain("TimelineItem");

        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms");
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Forms"));
        AngleSharp.Dom.IElement formsTable = app.Find(".component-family-table");
        AngleSharp.Dom.IElement checkboxRow = formsTable.QuerySelectorAll("tbody tr")
            .Single(row => row.QuerySelector("th")?.TextContent.Trim() == "Checkboxes, switches and toggles");
        checkboxRow.QuerySelector("a[href='components/forms/checkbox']").ShouldNotBeNull();

        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles"));
        app.FindAll(".component-parameter-table tbody code[data-component]")
            .Select(row => row.GetAttribute("data-component"))
            .Distinct()
            .ShouldContain("Checkbox");
        app.FindAll(".component-parameter-table tbody code[data-component]")
            .Select(row => row.GetAttribute("data-component"))
            .Distinct()
            .ShouldContain("CheckboxGroup");
    }

    [TestMethod]
    public void FamilyTableExampleLinksAreBaseRelative()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout");
        IRenderedComponent<App> app = context.Render<App>();

        AngleSharp.Dom.IElement[] links = app.FindAll(".component-family-table td:nth-child(3) a").ToArray();
        links.Length.ShouldBeGreaterThan(0);
        links.ShouldAllBe(link => !link.GetAttribute("href")!.StartsWith('/', StringComparison.Ordinal));
    }

    [TestMethod]
    public void FamilyTableHasResponsiveOverflowWrapper()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout");
        IRenderedComponent<App> app = context.Render<App>();

        app.Find(".component-family-table[role='region'][tabindex='0'] > table").ShouldNotBeNull();
    }

    [TestMethod]
    public void SelectionControlsShareOneDocumentationPage()
    {
        ComponentNavigationGroup forms = ComponentNavigation.Groups.Single(group => group.Href == "/components/forms");
        ComponentNavigationItem[] selectionControls = ComponentNavigation.Examples(forms)
            .Where(component => component.Href is "/components/forms/checkbox" or "/components/forms/switch" or "/components/actions/toggle-button")
            .ToArray();

        selectionControls.Length.ShouldBe(1);
        selectionControls[0].Href.ShouldBe("/components/forms/checkbox");
        selectionControls[0].Name.ShouldBe("Checkboxes, switches and toggles");

        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox");
        IRenderedComponent<App> app = context.Render<App>();

        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles"));
        app.Find("#checkbox-states").ShouldNotBeNull();
        app.Find("#switch-example").ShouldNotBeNull();
        app.Find("#checkbox-toggle-button-example").ShouldNotBeNull();
        string[] documentedComponents = app.FindAll(".component-parameter-table code[data-component]")
            .Select(component => component.GetAttribute("data-component")!)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        documentedComponents.ShouldContain("Checkbox");
        documentedComponents.ShouldContain("Switch");
        documentedComponents.ShouldContain("ToggleButton");

        foreach (string alias in new[] { "/components/forms/switch", "/components/actions/toggle-button" })
        {
            using var aliasContext = new BunitContext();
            aliasContext.JSInterop.Mode = JSRuntimeMode.Loose;
            aliasContext.Services.AddBeauoToasts();
            NavigationManager navigation = aliasContext.Services.GetRequiredService<NavigationManager>();
            navigation.NavigateTo(alias);
            IRenderedComponent<App> aliasApp = aliasContext.Render<App>();

            aliasApp.WaitForAssertion(() => aliasApp.Find("h1").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles"));
            navigation.Uri.ShouldEndWith("/components/forms/checkbox");
        }
    }

    [TestMethod]
    public void RemovedStaticPanelsAreAbsentFromTheComponentCatalog()
    {
        ComponentNavigation.Groups.SelectMany(group => group.Components)
            .Select(component => component.Name)
            .ShouldNotContain("ContentPanel");
        ComponentNavigation.Groups.SelectMany(group => group.Components)
            .Select(component => component.Name)
            .ShouldNotContain("HeaderPanel");
    }

    [TestMethod]
    public void GroupedChildComponentRoutesAreNotExposedSeparately()
    {
        string[] childRoutes =
        [
            "/components/actions/button-group",
            "/components/data/data-table-column",
            "/components/documentation/release",
            "/components/feedback/toast-item",
            "/components/forms/checkbox-group",
            "/components/layout/panel-group",
            "/components/layout/resizable-handle",
            "/components/layout/resizable-panel",
            "/components/layout/tab",
            "/components/layout/timeline-item",
            "/components/typography/inline-list-item"
        ];

        foreach (string route in childRoutes)
        {
            using var context = new BunitContext();
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            context.Services.AddBeauoToasts();
            context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

            IRenderedComponent<App> app = context.Render<App>();
            app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Page not found"));
        }
    }

    [TestMethod]
    public void AccordionPageIncludesPanelGroupExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/accordion");
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Accordion"));
        app.Find("#panel-group-accordion").ShouldNotBeNull();
    }

    [TestMethod]
    public void AccordionReferenceExampleIsInteractive()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/accordion");
        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement button = app.Find("#accordion-example button");
        button.GetAttribute("aria-expanded").ShouldBe("false");
        button.Click();
        app.Find("#accordion-example button").GetAttribute("aria-expanded").ShouldBe("true");
    }

    [TestMethod]
    [DataRow("/components/forms/checkbox", "Checkboxes, switches and toggles", "#checkbox-toggle-button-example button", "Bold: on")]
    [DataRow("/components/actions/button", "Buttons", "#button-group-example input[type=radio]:nth-of-type(1)", "Alignment: Center")]
    [DataRow("/components/forms/checkbox", "Checkboxes, switches and toggles", "#switch-example input[role=switch]", "Notifications: off")]
    public void SelectionControlReferenceExamplesAreInteractive(string route, string title, string selector, string expected)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe(title));

        string exampleId = selector[..selector.IndexOf(' ')];
        if (exampleId == "#button-group-example")
        {
            app.Find("#button-variants").TextContent.ShouldContain("Standard");
            app.FindAll("#button-group-example input[type=radio]")[1].Change(true);
        }
        else if (exampleId == "#switch-example")
        {
            app.Find(selector).Change(false);
        }
        else
        {
            app.Find(selector).Click();
        }

        AngleSharp.Dom.IElement status = app.Find($"{exampleId} [role=status]");
        if (status.QuerySelector("dd") is AngleSharp.Dom.IElement description)
        {
            description.TextContent.ShouldBe(expected[(expected.IndexOf(':') + 1)..].Trim());
        }
        else
        {
            status.TextContent.ShouldContain(expected);
        }
    }

    [TestMethod]
    public void BreadcrumbReferenceRevealsCollapsedAncestors()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/breadcrumb");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Breadcrumb"));
        AngleSharp.Dom.IElement example = app.Find("#breadcrumb-path");
        app.Find("#breadcrumb-path button[aria-expanded='false']").Click();

        example.QuerySelectorAll("a")
            .Select(link => link.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Home", "Products", "Computers", "Laptops" });
        example.QuerySelector("[aria-current]")!.GetAttribute("aria-current").ShouldBe("page");
    }

    [TestMethod]
    public void ButtonReferenceRouteShowsGroupedVariants()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/button");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Buttons"));

        AngleSharp.Dom.IElement example = app.Find("#button-variants");
        AngleSharp.Dom.IHtmlCollection<AngleSharp.Dom.IElement> buttons = example.QuerySelectorAll("button");
        example.QuerySelectorAll("h3")
            .Select(heading => heading.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Variants", "Icons", "Sizes" });
        buttons.Take(6)
            .Select(button => button.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Standard", "Destructive", "Disabled", "Loading", "Add item", "Continue" });
        buttons.Length.ShouldBe(13);
        buttons[1].GetAttribute("data-destructive").ShouldBe("true");
        buttons.Skip(4).Take(2).Count(button => button.QuerySelector("svg[aria-hidden='true']") is not null).ShouldBe(2);
        example.QuerySelector("code")!.TextContent.ShouldContain("IsDestructive=\"true\"");
    }

    [TestMethod]
    public void ButtonReferenceDemonstratesAdditionalActions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/button");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Buttons"));
        app.Find("#button-additional-actions button[aria-expanded]").Click();
        app.FindAll("#button-additional-actions button").Single(button => button.TextContent.Trim() == "Save a copy").Click();

        app.Find("#button-additional-actions [role=status]").TextContent.Trim().ShouldBe("Saved a copy.");
        app.Find("#button-additional-actions button[aria-expanded]").GetAttribute("aria-expanded").ShouldBe("false");
    }

    [TestMethod]
    public void LinkReferenceUsesVisibleVariantHeading()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/link");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Link"));

        app.Find("#link-variants").TextContent.ShouldContain("Navigation variants");
    }

    [TestMethod]
    public void InputReferenceHasLabeledResettableExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("TextInput"));

        AngleSharp.Dom.IElement example = app.Find("#input-display-name");
        AngleSharp.Dom.IElement label = example.QuerySelectorAll("label")
            .Single(label => label.TextContent.Contains("Display name"));
        label.GetAttribute("for").ShouldBe(example.QuerySelector("input[type='text']")!.Id);
        example.QuerySelectorAll("button").Any(button => button.TextContent.Contains("Reset input")).ShouldBeTrue();
    }

    [TestMethod]
    public void InputReferenceShowsValidationErrorsAndAcceptsValidInput()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");
        IRenderedComponent<App> app = context.Render<App>();
        AngleSharp.Dom.IElement example = app.Find("#input-validation");
        AngleSharp.Dom.IElement form = example.QuerySelector("form")!;

        form.Submit();
        app.WaitForAssertion(() =>
        {
            AngleSharp.Dom.IElement currentForm = app.Find("#input-validation form");
            int nameErrorCount = currentForm.TextContent.Split("Name is required.").Length - 1;
            nameErrorCount.ShouldBe(1);
            currentForm.QuerySelectorAll("[role=alert]").Length.ShouldBe(1);
        });
        example.QuerySelector("input[type=text]")!.Change("Ada");
        form.Submit();
        app.WaitForAssertion(() => example.TextContent.ShouldContain("Saved Ada."));
    }

    [TestMethod]
    [DataRow("/components/forms/checkbox")]
    public void CheckboxAndCheckboxGroupReferencesHaveLabeledExamples(string route)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Checkboxes, switches and toggles"));
        app.Find("#checkbox-states").TextContent.ShouldContain("Email updates");
        app.Find("#checkbox-states dl dt").TextContent.Trim().ShouldBe("Email updates");
        app.Find("#checkbox-states dl dd").TextContent.Trim().ShouldBe("on");
        app.Find("#checkbox-group-options").TextContent.ShouldContain("Topics");
        app.Find("#checkbox-group-options dl dt").TextContent.Trim().ShouldBe("Selected topics");
        app.Find("#checkbox-group-options dl dd").TextContent.Trim().ShouldBe("Forms");

        AngleSharp.Dom.IElement fieldset = app.FindAll("fieldset").Single(fieldset => fieldset.QuerySelector("legend")?.TextContent == "Topics");
        fieldset.QuerySelectorAll("label")
            .Select(label => label.TextContent.Trim())
            .ToArray()
            .ShouldBeEquivalentTo(new[] { "Feedback", "Forms", "Layout" });
        fieldset.QuerySelectorAll("input[type='checkbox']").Length.ShouldBe(3);
    }

    [TestMethod]
    public void SelectReferenceHasLabeledOptions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/select");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Select"));

        AngleSharp.Dom.IElement example = app.Find("#select-delivery-speed");
        example.QuerySelector("button[aria-label='Delivery speed']")!.Click();
        example.QuerySelector("input[type=search]")!.Input("express");
        AngleSharp.Dom.IHtmlCollection<AngleSharp.Dom.IElement> options = example.QuerySelectorAll(".select-option");
        options.Select(option => option.TextContent.Trim()).ToArray().ShouldBe(new[] { "Express" });
        options[0].Click();
        example.QuerySelector("dl dt")!.TextContent.Trim().ShouldBe("Selected speed");
        example.QuerySelector("dl dd")!.TextContent.Trim().ShouldBe("Express");
        example.QuerySelectorAll("button").Single(button => button.TextContent.Trim() == "Reset delivery speed").Click();
        example.QuerySelector("dl dd")!.TextContent.Trim().ShouldBe("Standard");
    }

    [TestMethod]
    public void MultiSelectReferenceDemonstratesSearchSelectionAndReset()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/multi-select");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("MultiSelect"));

        AngleSharp.Dom.IElement example = app.Find("#multi-select-frameworks");
        example.QuerySelector("[role=status] dt")!.TextContent.Trim().ShouldBe("Selected frameworks");
        example.QuerySelector("[role=status] dd")!.TextContent.Trim().ShouldBe("Blazor, React");
        example.QuerySelector("input[type=search]").ShouldBeNull();
        example.QuerySelector("button[aria-label='Frameworks']")!.Click();

        AngleSharp.Dom.IElement search = example.QuerySelector("input[type=search]")!;
        search.Input("vue");
        example.QuerySelectorAll(".option-items label")
            .Select(label => label.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Vue" });
        example.QuerySelector("[role=status] dd")!.TextContent.Trim().ShouldBe("Blazor, React");

        example.QuerySelector(".option-items input[type=checkbox]")!.Change(true);
        example.QuerySelector("[role=status] dd")!.TextContent.Trim().ShouldBe("Blazor, React, Vue");
        example.QuerySelector("button[aria-label='Frameworks']")!.TextContent.Trim().ShouldBe("3 selected");
        example.QuerySelector("input[type=search]")!.Input("Angular");
        example.QuerySelector(".select-all input[type=checkbox]")!.Change(true);
        example.QuerySelector("[role=status] dd")!.TextContent.Trim().ShouldBe("Angular, Blazor, React, Vue");

        example.QuerySelectorAll("button").Single(button => button.TextContent.Trim() == "Reset selection").Click();
        example.QuerySelector("[role=status] dd")!.TextContent.Trim().ShouldBe("Blazor, React");
        example.QuerySelector("button[aria-label='Frameworks']")!.TextContent.Trim().ShouldBe("2 selected");
    }

    [TestMethod]
    public void RadioGroupReferenceReportsItsSingleSelectedValue()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/radio-group");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("RadioGroup"));
        AngleSharp.Dom.IElement example = app.Find("#radio-group-choice");
        example.QuerySelector("dl dt")!.TextContent.Trim().ShouldBe("Selected plan");
        example.QuerySelector("dl dd")!.TextContent.Trim().ShouldBe("Standard");

        example.QuerySelectorAll("input[type=radio]")[1].Change(true);

        example.QuerySelector("dl dd")!.TextContent.Trim().ShouldBe("Plus");
    }

    [TestMethod]
    public void TabsReferenceShowsAccessibleTabComposition()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/tabs");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Tabs"));

        AngleSharp.Dom.IElement example = app.Find("#tabs-composition");
        example.QuerySelector("h3")!.TextContent.Trim().ShouldBe("Workspace views");
        example.QuerySelectorAll("[role='tab']")
            .Select(tab => tab.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Overview", "Details" });
        example.QuerySelectorAll("[role='tab']")[1].Click();
        example.QuerySelectorAll("[role='tab']")[1].GetAttribute("aria-selected").ShouldBe("true");
        example.QuerySelector("code")!.TextContent.ShouldContain("WorkspaceView.Details");
    }

    [TestMethod]
    public void TimelineItemReferenceUsesFixedDatedEntry()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/timeline");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Timeline and TimelineItem"));

        AngleSharp.Dom.IElement example = app.Find("#timeline-item-example");
        example.TextContent.ShouldContain("2026-07-19");
        example.TextContent.ShouldContain("Component families");
        example.QuerySelector("code")!.TextContent.ShouldContain("<TimelineItem>");
    }

    [TestMethod]
    public void DateTimeTextReferenceSeparatesRenderedValuesFromExplanations()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/typography/date-time-text");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("DateTimeText"));

        AngleSharp.Dom.IElement[] terms = app.FindAll("#date-time-text-example dl dt").ToArray();
        AngleSharp.Dom.IElement[] descriptions = app.FindAll("#date-time-text-example dl dd").ToArray();
        terms.Select(term => term.TextContent.Trim()).ShouldBe(new[] { "Calendar date", "Date and time", "Date with UTC offset", "Time of day" });
        descriptions.Length.ShouldBe(4);
        descriptions[0].QuerySelector("output")!.TextContent.Trim().ShouldBe("2026-07-19");
        descriptions[0].TextContent.ShouldContain("without a time component");
        descriptions[1].QuerySelector("output")!.TextContent.Trim().ShouldBe("2026-07-19 09:30");
        descriptions[1].TextContent.ShouldContain("24-hour form");
        descriptions[2].QuerySelector("output")!.TextContent.Trim().ShouldBe("2026-07-19 +00:00");
        descriptions[2].TextContent.ShouldContain("UTC's +00:00 offset");
        descriptions[3].QuerySelector("output")!.TextContent.Trim().ShouldBe("09:30");
        descriptions[3].TextContent.ShouldContain("without a calendar date");
    }

    [TestMethod]
    public void InputReferenceResetsItsValueToDocumentedDefault()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("TextInput"));

        AngleSharp.Dom.IElement input = app.Find("#input-display-name input[type='text']");
        app.Find("#input-display-name dl dt").TextContent.Trim().ShouldBe("Current value");
        app.Find("#input-display-name dl dd").TextContent.Trim().ShouldBe("Ada Lovelace");
        input.Change("Grace Hopper");
        app.FindAll("button").Single(button => button.TextContent.Contains("Reset input")).Click();

        input.GetAttribute("value").ShouldBe("Ada Lovelace");
        app.Find("#input-display-name dl dd").TextContent.Trim().ShouldBe("Ada Lovelace");
    }

    [TestMethod]
    public void ToastHostReferenceExplainsSharedHost()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/toast-host");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("ToastHost and items"));

        AngleSharp.Dom.IElement example = app.Find("#toast-host-shared");
        example.TextContent.ShouldContain("one shared host");
        example.QuerySelector("code")!.TextContent.ShouldContain("Show timed notification");
        app.Find("main").TextContent.ShouldContain("AddBeauoToasts");
        app.Find("main").TextContent.ShouldContain("Dismiss");
    }

    [TestMethod]
    public void AlertReferenceShowsSeverityVariantsAndDismissal()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/alert");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Alert"));

        AngleSharp.Dom.IElement example = app.Find("#alert-variants");
        example.QuerySelectorAll("[data-alert]").Length.ShouldBe(4);
        example.QuerySelector("code")!.TextContent.ShouldContain("Dismissible=\"true\"");
    }

    [TestMethod]
    public void FeedbackIndexLinksToComponentGroupsAndCombinedDemo()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Feedback"));

        AngleSharp.Dom.IElement main = app.Find("main");
        string[] feedbackLinks = main.QuerySelectorAll("a[href^='components/feedback/']")
            .Select(link => link.GetAttribute("href")!)
            .ToArray();
        feedbackLinks.ShouldContain("components/feedback/alert");
        main.QuerySelector("a[href='feedback-demo']").ShouldNotBeNull();
    }

    [TestMethod]
    public void LegacyFeedbackDemoKeepsCombinedExamplesAndVisibleSections()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/feedback-demo");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Feedback"));

        app.Find("#toast-notifications").ShouldNotBeNull();
        app.Find("#toast-notifications dl[role=status] dt").TextContent.Trim().ShouldBe("Notification status");
        app.Find("#action-history").ShouldNotBeNull();
        app.Find("#loader").ShouldNotBeNull();
        app.Find("#loader dl[role=status] dt").TextContent.Trim().ShouldBe("State");
        string[] controlRowHeadings = new[]
        {
            "#toast-notifications .component-example-demo .row",
            "#action-history .component-example-demo .row",
            "#loader .component-example-demo .row"
        }
            .Select(selector => app.Find(selector).PreviousElementSibling?.TextContent.Trim() ?? string.Empty)
            .ToArray();
        controlRowHeadings.ShouldBeEquivalentTo(new[] { "Toast controls", "Action history controls", "Loader states" });

        app.FindAll("button").Single(button => button.TextContent.Contains("Record player action")).Click();
        app.FindAll("#action-history [data-action-entry]").Count.ShouldBe(1);
    }

    [TestMethod]
    public void SvgIconReferenceUsesLocalAssetAndMeaningfulAlt()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals/svg-icon");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("SvgIcon"));

        IReadOnlyList<AngleSharp.Dom.IElement> icons = app.FindAll("#svg-icon-sizes img");
        icons.Count.ShouldBe(3);
        icons.All(icon => icon.GetAttribute("src") == "_content/beauo.style/icons/check.svg").ShouldBeTrue();
        icons.Select(icon => icon.GetAttribute("alt")).ToArray().ShouldBe(new[] { "", "Task complete", "" });
    }

    [TestMethod]
    public void ShapeReferenceShowsNamedTokenVariants()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals/shape");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Shape"));

        AngleSharp.Dom.IElement example = app.Find("#shape-tag-variants");
        example.TextContent.ShouldContain("New");
        example.TextContent.ShouldContain("Technical");
        example.TextContent.ShouldContain("Patch");
        example.QuerySelector("code")!.TextContent.ShouldContain("_newTag");
        example.QuerySelector("code")!.TextContent.ShouldContain("Shape Type=\"ShapeClass.Tag\"");
    }

    [TestMethod]
    public void ReleaseReferenceMatchesRecordedReleaseFacts()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/documentation/release");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Release timeline and entries"));

        AngleSharp.Dom.IElement example = app.Find("#release-component-example");
        example.TextContent.ShouldContain("0.1.0");
        example.TextContent.ShouldContain("2026-07-19");
        example.TextContent.ShouldContain("Initial beta release of beauo");
        example.QuerySelector("dl dt")!.TextContent.Trim().ShouldBe("Version");
        example.QuerySelector("dl dd")!.TextContent.ShouldContain("0.1.0");
        example.QuerySelectorAll("dl dt").Length.ShouldBe(3);
        example.QuerySelectorAll("dl dd").Length.ShouldBe(3);
        example.TextContent.ShouldContain("What's New");
        example.TextContent.ShouldContain("What's Changed");
        example.TextContent.ShouldContain("Fixes");
    }

    [TestMethod]
    public void ReleaseNotesTimelineReferenceShowsMultipleReleases()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/documentation/release-notes-timeline");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Release Notes"));

        AngleSharp.Dom.IElement example = app.Find("#release-notes-timeline-example");
        example.QuerySelectorAll("[data-release-entry]").Length.ShouldBe(2);
        example.TextContent.ShouldContain("0.2.0");
        example.TextContent.ShouldContain("0.1.0");
    }

    [TestMethod]
    public void ReleaseHistoryRouteRetainsRecordedEntry()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/releases");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Release history"));

        AngleSharp.Dom.IElement example = app.Find("#release-history");
        example.TextContent.ShouldContain("0.1.0");
        example.TextContent.ShouldContain("2026-07-19");
        example.TextContent.ShouldContain("Initial beta release of beauo");
    }
}