using Beauo.Components;
using Beauo.Components.Feedback;
using Bunit;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Microsoft.Extensions.DependencyInjection;
using Web.Client;
using Web.Client.Components.Documentation;
using Web.Client.Layout;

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
        layout.Find("nav#docs-navigation-links .docs-nav-heading").TextContent.Trim().ShouldBe("Components");
        layout.Find("nav#docs-navigation-links a[href='releases']").ShouldNotBeNull();
        layout.FindAll("a.docs-nav-family-heading").Count.ShouldBe(0);
        toggle.Click();
        layout.Find("button[aria-controls='docs-navigation-links']").GetAttribute("aria-expanded").ShouldBe("true");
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
        app.Find("main img[src='_content/beauo.style/icons/check.svg']").ShouldNotBeNull();
        app.Find("#svg-cheat-sheet-icons .row").TextContent.Trim().ShouldBe("Check");
    }

    [TestMethod]
    public void NamedCheckIconRendersTheBundledAsset()
    {
        using var context = new BunitContext();
        IRenderedComponent<SvgIcon> icon = context.Render<Beauo.Components.SvgIcon>(parameters => parameters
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
        context.Services.AddBeauoToasts();
        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>(parameters => parameters
            .Add(component => component.Body, builder => builder.AddContent(0, "Example")));

        layout.Find(".docs-layout").GetAttribute("data-theme").ShouldBeNull();
        layout.Find("button[aria-label='Use dark theme']").Click();
        layout.Find(".docs-layout").GetAttribute("data-theme").ShouldBe("dark");
        layout.Find("button[aria-label='Use light theme']").Click();
        layout.Find(".docs-layout").GetAttribute("data-theme").ShouldBeNull();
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
        AngleSharp.Dom.IElement? componentLink = navigation.QuerySelector("a[href$='components/forms/input']");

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
        AngleSharp.Dom.IElement[] componentLinks = navigation.QuerySelectorAll("a[href^='components/']")
            .Where(link => link.GetAttribute("href")!.Split('/').Length == 3)
            .ToArray();
        string?[] componentHrefs = componentLinks.Select(link => link.GetAttribute("href")).ToArray();

        componentHrefs.Distinct().Count().ShouldBe(componentLinks.Length);
        componentHrefs.ShouldNotContain("components/core/page-transition-page");
        componentHrefs.ShouldNotContain("components/feedback/toast-item");
        componentHrefs.ShouldNotContain("components/documentation/release");
        componentHrefs.ShouldContain("components/layout/resizable-panel-group");
        componentHrefs.ShouldNotContain("components/layout/resizable-panel");
        componentHrefs.ShouldNotContain("components/layout/resizable-handle");
        componentHrefs.ShouldContain("components/forms/multi-select");
        componentHrefs.ShouldContain("components/layout/breadcrumb");
        componentHrefs.ShouldContain("components/layout/scroll-area");
        componentHrefs.ShouldContain("components/layout/accordion");
        componentHrefs.ShouldContain("components/layout/content-panel");
        componentHrefs.ShouldContain("components/layout/header-panel");
        componentHrefs.ShouldContain("components/layout/panel-group");
        componentHrefs.ShouldContain("components/actions/button");
        componentHrefs.ShouldNotContain("components/actions/button-group");
        componentLinks.Single(link => link.GetAttribute("href") == "components/actions/button").TextContent.Trim().ShouldBe("Button and ButtonGroup");
        componentHrefs.ShouldContain("components/actions/toggle-button");
        componentHrefs.ShouldContain("components/forms/checkbox");
        componentHrefs.ShouldNotContain("components/forms/checkbox-group");
        componentLinks.Single(link => link.GetAttribute("href") == "components/forms/checkbox").TextContent.Trim().ShouldBe("Checkbox and CheckboxGroup");
        componentHrefs.ShouldContain("components/forms/switch");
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
            .Add(component => component.Body, builder => builder.AddMarkupContent(0, "<h1>Input</h1>")));
        string?[] activeComponentHrefs = layout.FindAll("nav a.active[href^='components/']")
            .Where(link => link.GetAttribute("href")!.Split('/').Length == 3)
            .Select(link => link.GetAttribute("href"))
            .ToArray();

        activeComponentHrefs.ShouldBe(new[] { "components/forms/input" });
    }

[TestMethod]
    public void FormLabelExamplePlacesLabelAndControlInTheSameRow()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/form-label");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("FormLabel"));

        IRenderedComponent<Beauo.Components.Settings.Input> input = app.FindComponent<Beauo.Components.Settings.Input>();
        AngleSharp.Dom.IElement exampleRow = app.Find("#form-label-example .field-row");
        exampleRow.Children[0].TagName.ShouldBe("LABEL");
        exampleRow.Children[1].TagName.ShouldBe("INPUT");
        exampleRow.Children[0].GetAttribute("for").ShouldBe("project-name");
        input.Find("input").Id.ShouldBe("project-name");
        input.Find("input").GetAttribute("value").ShouldBe("Beauo docs");
    }

    [TestMethod]
    public void VisualsFamilyPageLinksToReferencesWithoutExamples()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Graphics and shapes"));

        AngleSharp.Dom.IElement main = app.Find("main");
        main.QuerySelectorAll("a[href^='components/visuals/']")
            .Select(link => link.GetAttribute("href"))
            .ToArray()
            .ShouldBeEquivalentTo(new[] { "components/visuals/shape", "components/visuals/svg-icon" });
        main.QuerySelectorAll(".component-example").Length.ShouldBe(0);
    }

    [TestMethod]
    public void DocumentationFamilyPageLinksToReferencesWithoutExamples()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/documentation");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Release components"));

        AngleSharp.Dom.IElement main = app.Find("main");
        main.QuerySelectorAll("a[href^='components/documentation/']")
            .Select(link => link.GetAttribute("href"))
            .ToArray()
            .ShouldBeEquivalentTo(new[] { "components/documentation/release-notes-timeline" });
        main.QuerySelectorAll(".component-example").Length.ShouldBe(0);
    }

    [TestMethod]
    public void EveryCatalogComponentRouteRendersItsOwnExample()
    {
        foreach (ComponentNavigationItem? component in ComponentNavigation.Groups.SelectMany(group => group.Components))
        {
            using var context = new BunitContext();
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            context.Services.AddBeauoToasts();
            context.Services.GetRequiredService<NavigationManager>().NavigateTo(component.Href);

            IRenderedComponent<App> app = context.Render<App>();
            string expectedTitle = component.Href switch
            {
                "/components/actions/button" => "Button and ButtonGroup",
                "/components/forms/checkbox" => "Checkbox and CheckboxGroup",
                _ => component.Name
            };
            app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe(expectedTitle));
            AngleSharp.Dom.IElement[] examples = app.FindAll("main .component-example").ToArray();
            examples.Length.ShouldBeGreaterThan(0);
            foreach (AngleSharp.Dom.IElement example in examples)
            {
                AngleSharp.Dom.IElement? code = example.QuerySelector("pre code");
                code.ShouldNotBeNull();
                code!.TextContent.Trim().ShouldNotBeEmpty();
            }
        }
    }

    [TestMethod]
    [DataRow("/components/layout/accordion", "Accordion")]
    [DataRow("/components/layout/content-panel", "ContentPanel")]
    [DataRow("/components/layout/header-panel", "HeaderPanel")]
    [DataRow("/components/layout/panel-group", "PanelGroup")]
    public void PanelReferencePagesAreReachable(string route, string title)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe(title));
        app.FindAll("main code").Count.ShouldBeGreaterThan(0);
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
    [DataRow("/components/actions/toggle-button", "ToggleButton", "#toggle-button-example button", "Bold: on")]
    [DataRow("/components/actions/button", "Button and ButtonGroup", "#button-group-example input[type=radio]:nth-of-type(1)", "Alignment: Center")]
    [DataRow("/components/actions/button-group", "Button and ButtonGroup", "#button-group-example input[type=radio]:nth-of-type(1)", "Alignment: Center")]
    [DataRow("/components/forms/switch", "Switch", "#switch-example input[role=switch]", "Notifications: off")]
    public void SelectionControlReferenceExamplesAreInteractive(string route, string title, string selector, string expected)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe(title));

        if (title == "Button and ButtonGroup")
        {
            app.Find("#button-variants").TextContent.ShouldContain("Standard");
            app.FindAll("#button-group-example input[type=radio]")[1].Change(true);
        }
        else if (title == "Switch")
        {
            app.Find(selector).Change(false);
        }
        else
        {
            app.Find(selector).Click();
        }

        AngleSharp.Dom.IElement status = title == "Button and ButtonGroup"
            ? app.Find("#button-group-example [role=status]")
            : app.Find("main [role=status]");
        status.TextContent.ShouldContain(expected);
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
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Button and ButtonGroup"));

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
        buttons.Length.ShouldBe(12);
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
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Button and ButtonGroup"));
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
    public void PageTransitionReferenceRouteExplainsComposition()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/core/page-transition");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("PageTransition"));

        AngleSharp.Dom.IElement example = app.Find("#transition-panels");
        example.TextContent.ShouldContain("Transition controls");
        example.QuerySelectorAll(".demo-transition-panel").Length.ShouldBe(1);
        example.QuerySelectorAll("button").Single(button => button.TextContent.Contains("Show details")).Click();
        app.WaitForAssertion(() => example.TextContent.ShouldContain("Details panel"));
        example.QuerySelector("code")!.TextContent.ShouldContain("PageTransitionPage");
    }

    [TestMethod]
    public void PageTransitionPageReferenceUsesVisibleControlHeading()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/core/page-transition-page");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("PageTransitionPage"));

        app.Find("#transition-page-composition").TextContent.ShouldContain("Panel controls");
    }

    [TestMethod]
    public void InputReferenceHasLabeledResettableExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Input"));

        AngleSharp.Dom.IElement label = app.FindAll("label").Single(label => label.TextContent.Contains("Display name"));
        label.GetAttribute("for").ShouldBe(app.Find("input[type='text']").Id);
        app.FindAll("button").Any(button => button.TextContent.Contains("Reset input")).ShouldBeTrue();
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
    [DataRow("/components/forms/checkbox-group")]
    public void CheckboxAndCheckboxGroupReferencesHaveLabeledExamples(string route)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Checkbox and CheckboxGroup"));
        app.Find("#checkbox-states").TextContent.ShouldContain("Email updates");
        app.Find("#checkbox-group-options").TextContent.ShouldContain("Topics");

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
        example.TextContent.ShouldContain("Selected speed: Express");
        example.QuerySelectorAll("button").Single(button => button.TextContent.Trim() == "Reset delivery speed").Click();
        example.TextContent.ShouldContain("Selected speed: Standard");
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
        example.QuerySelector("[role=status]")!.TextContent.Trim().ShouldBe("Selected frameworks: Blazor, React");
        example.QuerySelector("input[type=search]").ShouldBeNull();
        example.QuerySelector("button[aria-label='Frameworks']")!.Click();

        AngleSharp.Dom.IElement search = example.QuerySelector("input[type=search]")!;
        search.Input("vue");
        example.QuerySelectorAll(".option-items label")
            .Select(label => label.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Vue" });
        example.QuerySelector("[role=status]")!.TextContent.Trim().ShouldBe("Selected frameworks: Blazor, React");

        example.QuerySelector(".option-items input[type=checkbox]")!.Change(true);
        example.QuerySelector("[role=status]")!.TextContent.Trim().ShouldBe("Selected frameworks: Blazor, React, Vue");
        example.QuerySelector("button[aria-label='Frameworks']")!.TextContent.Trim().ShouldBe("3 selected");
        example.QuerySelector("input[type=search]")!.Input("Angular");
        example.QuerySelector(".select-all input[type=checkbox]")!.Change(true);
        example.QuerySelector("[role=status]")!.TextContent.Trim().ShouldBe("Selected frameworks: Angular, Blazor, React, Vue");

        example.QuerySelectorAll("button").Single(button => button.TextContent.Trim() == "Reset selection").Click();
        example.QuerySelector("[role=status]")!.TextContent.Trim().ShouldBe("Selected frameworks: Blazor, React");
        example.QuerySelector("button[aria-label='Frameworks']")!.TextContent.Trim().ShouldBe("2 selected");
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
        app.FindAll("[role='tab']")
            .Select(tab => tab.TextContent.Trim())
            .ToArray()
            .ShouldBe(new[] { "Overview", "Details" });
        example.QuerySelector("code")!.TextContent.ShouldContain("<Tab");
    }

    [TestMethod]
    public void TimelineItemReferenceUsesFixedDatedEntry()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/timeline-item");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("TimelineItem"));

        AngleSharp.Dom.IElement example = app.Find("#timeline-item-example");
        example.TextContent.ShouldContain("2026-07-19");
        example.TextContent.ShouldContain("Component families");
        example.QuerySelector("code")!.TextContent.ShouldContain("<TimelineItem>");
    }

    [TestMethod]
    public void DateTextReferenceUsesFixedFormattedDate()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/typography/date-text");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("DateText"));

        app.Find("#date-text-example").TextContent.ShouldContain("2026-07-19");
    }

    [TestMethod]
    public void InputReferenceResetsItsValueToDocumentedDefault()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Input"));

        AngleSharp.Dom.IElement input = app.Find("#input-display-name input[type='text']");
        input.Change("Grace Hopper");
        app.FindAll("button").Single(button => button.TextContent.Contains("Reset input")).Click();

        input.GetAttribute("value").ShouldBe("Ada Lovelace");
    }

    [TestMethod]
    public void ToastHostReferenceExplainsSharedHost()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/toast-host");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("ToastHost"));

        AngleSharp.Dom.IElement example = app.Find("#toast-host-shared");
        example.TextContent.ShouldContain("one shared host");
        example.QuerySelector("code")!.TextContent.ShouldContain("Show timed notification");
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
    public void FeedbackIndexLinksToReferencesAndLegacyDemo()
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
        app.Find("#action-history").ShouldNotBeNull();
        app.Find("#loader").ShouldNotBeNull();
        app.FindAll(".demo-variant-set")
            .Select(group => group.PreviousElementSibling?.TextContent.Trim() ?? string.Empty)
            .ToArray()
            .ShouldBeEquivalentTo(new[] { "Toast controls", "Action history controls", "Loader states" });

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
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Release"));

        AngleSharp.Dom.IElement example = app.Find("#release-component-example");
        example.TextContent.ShouldContain("0.1.0");
        example.TextContent.ShouldContain("2026-07-19");
        example.TextContent.ShouldContain("Initial beta release of beauo");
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