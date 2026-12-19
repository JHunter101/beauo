using Beauo.Components.Feedback;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Web.Client;
using Web.Client.Components.Documentation;
using Web.Client.Layout;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class DocumentationSiteTests
{
    [TestMethod]
    public void LayoutProvidesAccessibleNavigationAndMainContent()
    {
        using var context = new BunitContext();
        context.Services.AddBeauoToasts();

        IRenderedComponent<MainLayout> layout = context.Render<MainLayout>(parameters => parameters
            .Add(component => component.Body, builder => builder.AddMarkupContent(0, "<h1>Page heading</h1>")));

        AngleSharp.Dom.IElement navigation = layout.Find("nav[aria-label='Documentation']");
        Assert.IsNotNull(navigation.QuerySelector("a[href='./']"));
        Assert.AreEqual("Page heading", layout.Find("main").TextContent.Trim());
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

        Assert.IsNotNull(componentLink);
        Assert.AreEqual("components/forms/input", componentLink.GetAttribute("href"));
        Assert.AreEqual(0, navigation.QuerySelectorAll("a[href^='/']").Length);
    }

    [TestMethod]
    public void LayoutRenders61UniqueComponentLinksGroupedByFamily()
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

        Assert.AreEqual(61, componentLinks.Length);
        Assert.AreEqual(61, componentHrefs.Distinct().Count());
        CollectionAssert.Contains(componentHrefs, "components/layout/resizable-panel-group");
        CollectionAssert.Contains(componentHrefs, "components/layout/resizable-panel");
        CollectionAssert.Contains(componentHrefs, "components/layout/resizable-handle");
        CollectionAssert.Contains(componentHrefs, "components/forms/multi-select");
        CollectionAssert.Contains(componentHrefs, "components/layout/breadcrumb");
        CollectionAssert.Contains(componentHrefs, "components/layout/scroll-area");
        CollectionAssert.Contains(componentHrefs, "components/layout/accordion");
        CollectionAssert.Contains(componentHrefs, "components/layout/content-panel");
        CollectionAssert.Contains(componentHrefs, "components/layout/header-panel");
        CollectionAssert.Contains(componentHrefs, "components/layout/panel-group");
        CollectionAssert.Contains(componentHrefs, "components/actions/button");
        CollectionAssert.Contains(componentHrefs, "components/actions/button-group");
        CollectionAssert.Contains(componentHrefs, "components/actions/toggle-button");
        CollectionAssert.Contains(componentHrefs, "components/forms/switch");
        CollectionAssert.Contains(componentHrefs, "components/forms/form-label");
        CollectionAssert.Contains(componentHrefs, "components/feedback/alert");
        CollectionAssert.Contains(componentHrefs, "components/feedback/tooltip");
        CollectionAssert.Contains(componentHrefs, "components/data/data-table-column");
        Assert.IsNotNull(navigation.QuerySelector("a[href='components/styling']"));
        StringAssert.Contains(navigation.TextContent, "Actions");
        StringAssert.Contains(navigation.TextContent, "Button");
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

        CollectionAssert.AreEqual(new[] { "components/forms/input" }, activeComponentHrefs);
    }

    [TestMethod]
    public void VisualsFamilyPageLinksToReferencesWithoutExamples()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Graphics and shapes", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement main = app.Find("main");
        CollectionAssert.AreEquivalent(
            new[] { "components/visuals/shape", "components/visuals/svg-icon" },
            main.QuerySelectorAll("a[href^='components/visuals/']")
                .Select(link => link.GetAttribute("href"))
                .ToArray());
        Assert.AreEqual(0, main.QuerySelectorAll(".component-example").Length);
    }

    [TestMethod]
    public void DocumentationFamilyPageLinksToReferencesWithoutExamples()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/documentation");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Release components", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement main = app.Find("main");
        CollectionAssert.AreEquivalent(
            new[] { "components/documentation/release", "components/documentation/release-notes-timeline" },
            main.QuerySelectorAll("a[href^='components/documentation/']")
                .Select(link => link.GetAttribute("href"))
                .ToArray());
        Assert.AreEqual(0, main.QuerySelectorAll(".component-example").Length);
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
            app.WaitForAssertion(() => Assert.AreEqual(component.Name, app.Find("h1").TextContent.Trim()));
            Assert.IsTrue(app.FindAll("main .component-example").Count > 0, component.Href);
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
        app.WaitForAssertion(() => Assert.AreEqual(title, app.Find("h1").TextContent.Trim()));
        Assert.IsTrue(app.FindAll("main code").Count > 0);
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
        Assert.AreEqual("false", button.GetAttribute("aria-expanded"));
        button.Click();
        Assert.AreEqual("true", app.Find("#accordion-example button").GetAttribute("aria-expanded"));
    }

    [TestMethod]
    [DataRow("/components/actions/toggle-button", "ToggleButton", "#toggle-button-example button", "Bold: on")]
    [DataRow("/components/actions/button-group", "ButtonGroup", "#button-group-example input[type=radio]:nth-of-type(1)", "Alignment: Center")]
    [DataRow("/components/forms/switch", "Switch", "#switch-example input[role=switch]", "Notifications: off")]
    public void SelectionControlReferenceExamplesAreInteractive(string route, string title, string selector, string expected)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);
        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual(title, app.Find("h1").TextContent.Trim()));

        if (title == "ButtonGroup")
        {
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

        StringAssert.Contains(app.Find("main [role=status]").TextContent, expected);
    }

    [TestMethod]
    public void BreadcrumbReferenceRevealsCollapsedAncestors()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/breadcrumb");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Breadcrumb", app.Find("h1").TextContent.Trim()));
        AngleSharp.Dom.IElement example = app.Find("#breadcrumb-path");
        app.Find("#breadcrumb-path button[aria-expanded='false']").Click();

        CollectionAssert.AreEqual(new[] { "Home", "Products", "Computers", "Laptops" },
            example.QuerySelectorAll("a").Select(link => link.TextContent.Trim()).ToArray());
        Assert.AreEqual("page", example.QuerySelector("[aria-current]")!.GetAttribute("aria-current"));
    }

    [TestMethod]
    public void ButtonReferenceRouteShowsGroupedVariants()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/button");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Button", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#button-variants");
        AngleSharp.Dom.IHtmlCollection<AngleSharp.Dom.IElement> buttons = example.QuerySelectorAll("button");
        CollectionAssert.AreEqual(
            new[] { "Variants", "Sizes" },
            example.QuerySelectorAll("h3").Select(heading => heading.TextContent.Trim()).ToArray());
        CollectionAssert.AreEqual(
            new[] { "Standard", "Thick", "Disabled", "Loading" },
            buttons.Take(4).Select(button => button.TextContent.Trim()).ToArray());
        Assert.AreEqual(10, buttons.Length);
        StringAssert.Contains(example.QuerySelector("code")!.TextContent, "Thick=\"true\"");
    }

    [TestMethod]
    public void ButtonReferenceDemonstratesAdditionalActions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/button");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Button", app.Find("h1").TextContent.Trim()));
        app.Find("#button-additional-actions button[aria-expanded]").Click();
        app.FindAll("#button-additional-actions button").Single(button => button.TextContent.Trim() == "Save a copy").Click();

        Assert.AreEqual("Saved a copy.", app.Find("#button-additional-actions [role=status]").TextContent.Trim());
        Assert.AreEqual("false", app.Find("#button-additional-actions button[aria-expanded]").GetAttribute("aria-expanded"));
    }

    [TestMethod]
    public void LinkReferenceUsesVisibleVariantHeading()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/actions/link");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Link", app.Find("h1").TextContent.Trim()));

        StringAssert.Contains(app.Find("#link-variants").TextContent, "Navigation variants");
    }

    [TestMethod]
    public void PageTransitionReferenceRouteExplainsComposition()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/core/page-transition");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("PageTransition", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#transition-panels");
        StringAssert.Contains(example.TextContent, "Transition controls");
        Assert.AreEqual(1, example.QuerySelectorAll(".demo-transition-panel").Length);
        example.QuerySelectorAll("button").Single(button => button.TextContent.Contains("Show details")).Click();
        app.WaitForAssertion(() => StringAssert.Contains(example.TextContent, "Details panel"));
        StringAssert.Contains(example.QuerySelector("code")!.TextContent, "PageTransitionPage");
    }

    [TestMethod]
    public void PageTransitionPageReferenceUsesVisibleControlHeading()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/core/page-transition-page");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("PageTransitionPage", app.Find("h1").TextContent.Trim()));

        StringAssert.Contains(app.Find("#transition-page-composition").TextContent, "Panel controls");
    }

    [TestMethod]
    public void InputReferenceHasLabeledResettableExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Input", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement label = app.FindAll("label").Single(label => label.TextContent.Contains("Display name"));
        Assert.AreEqual(app.Find("input[type='text']").Id, label.GetAttribute("for"));
        Assert.IsTrue(app.FindAll("button").Any(button => button.TextContent.Contains("Reset input")));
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
        app.WaitForAssertion(() => StringAssert.Contains(example.TextContent, "Name is required."));
        example.QuerySelector("input[type=text]")!.Change("Ada");
        form.Submit();
        app.WaitForAssertion(() => StringAssert.Contains(example.TextContent, "Saved Ada."));
    }

    [TestMethod]
    public void CheckboxGroupReferenceHasLabeledOptions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/checkbox-group");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("CheckboxGroup", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement fieldset = app.FindAll("fieldset").Single(fieldset => fieldset.QuerySelector("legend")?.TextContent == "Topics");
        CollectionAssert.AreEquivalent(
            new[] { "Feedback", "Forms", "Layout" },
            fieldset.QuerySelectorAll("label").Select(label => label.TextContent.Trim()).ToArray());
        Assert.AreEqual(3, fieldset.QuerySelectorAll("input[type='checkbox']").Length);
    }

    [TestMethod]
    public void SelectReferenceHasLabeledOptions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/select");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Select", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement select = app.Find("select[aria-label='Delivery speed']");
        CollectionAssert.AreEqual(
            new[] { "Standard", "Express" },
            select.QuerySelectorAll("option").Select(option => option.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void MultiSelectReferenceDemonstratesSearchSelectionAndReset()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/multi-select");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("MultiSelect", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#multi-select-frameworks");
        Assert.AreEqual("Selected frameworks: Blazor, React", example.QuerySelector("[role=status]")!.TextContent.Trim());

        AngleSharp.Dom.IElement search = example.QuerySelector("input[type=search]")!;
        search.Input("vue");
        CollectionAssert.AreEqual(
            new[] { "Vue" },
            example.QuerySelectorAll("label").Select(label => label.TextContent.Trim()).ToArray());
        Assert.AreEqual("Selected frameworks: Blazor, React", example.QuerySelector("[role=status]")!.TextContent.Trim());

        search = example.QuerySelector("input[type=search]")!;
        search.Input("Angular");
        example.QuerySelector("input[type=checkbox]")!.Change(true);
        Assert.AreEqual("Selected frameworks: Angular, Blazor, React", example.QuerySelector("[role=status]")!.TextContent.Trim());

        example.QuerySelector("button")!.Click();
        Assert.AreEqual("Selected frameworks: Blazor, React", example.QuerySelector("[role=status]")!.TextContent.Trim());
    }

    [TestMethod]
    public void TabsReferenceShowsAccessibleTabComposition()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/tabs");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Tabs", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#tabs-composition");
        Assert.AreEqual("Workspace views", example.QuerySelector("h3")!.TextContent.Trim());
        CollectionAssert.AreEqual(
            new[] { "Overview", "Details" },
            app.FindAll("[role='tab']").Select(tab => tab.TextContent.Trim()).ToArray());
        StringAssert.Contains(example.QuerySelector("code")!.TextContent, "<Tab");
    }

    [TestMethod]
    public void TimelineItemReferenceUsesFixedDatedEntry()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/timeline-item");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("TimelineItem", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#timeline-item-example");
        StringAssert.Contains(example.TextContent, "2026-07-19");
        StringAssert.Contains(example.TextContent, "Component families");
        StringAssert.Contains(example.QuerySelector("code")!.TextContent, "<TimelineItem>");
    }

    [TestMethod]
    public void DateTextReferenceUsesFixedFormattedDate()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/typography/date-text");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("DateText", app.Find("h1").TextContent.Trim()));

        StringAssert.Contains(app.Find("#date-text-example").TextContent, "2026-07-19");
    }

    [TestMethod]
    public void InputReferenceResetsItsValueToDocumentedDefault()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/input");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Input", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement input = app.Find("#input-display-name input[type='text']");
        input.Change("Grace Hopper");
        app.FindAll("button").Single(button => button.TextContent.Contains("Reset input")).Click();

        Assert.AreEqual("Ada Lovelace", input.GetAttribute("value"));
    }

    [TestMethod]
    public void ToastHostReferenceExplainsSharedHost()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/toast-host");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("ToastHost", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#toast-host-shared");
        StringAssert.Contains(example.TextContent, "one shared host");
        StringAssert.Contains(example.QuerySelector("code")!.TextContent, "<ToastHost");
    }

    [TestMethod]
    public void AlertReferenceShowsSeverityVariantsAndDismissal()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback/alert");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Alert", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#alert-variants");
        Assert.AreEqual(4, example.QuerySelectorAll("[data-alert]").Length);
        StringAssert.Contains(example.QuerySelector("code")!.TextContent, "Dismissible=\"true\"");
    }

    [TestMethod]
    public void FeedbackIndexLinksToReferencesAndLegacyDemo()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/feedback");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Feedback", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement main = app.Find("main");
        string[] feedbackLinks = main.QuerySelectorAll("a[href^='components/feedback/']")
            .Select(link => link.GetAttribute("href")!)
            .ToArray();
        CollectionAssert.Contains(feedbackLinks, "components/feedback/alert");
        Assert.IsNotNull(main.QuerySelector("a[href='feedback-demo']"));
    }

    [TestMethod]
    public void LegacyFeedbackDemoKeepsCombinedExamplesAndVisibleSections()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/feedback-demo");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Feedback", app.Find("h1").TextContent.Trim()));

        Assert.IsNotNull(app.Find("#toast-notifications"));
        Assert.IsNotNull(app.Find("#action-history"));
        Assert.IsNotNull(app.Find("#loader"));
        CollectionAssert.AreEquivalent(
            new[] { "Toast controls", "Action history controls", "Loader states" },
            app.FindAll(".demo-variant-set")
                .Select(group => group.PreviousElementSibling?.TextContent.Trim() ?? string.Empty)
                .ToArray());

        app.FindAll("button").Single(button => button.TextContent.Contains("Record player action")).Click();
        Assert.AreEqual(1, app.FindAll("#action-history [data-action-entry]").Count);
    }

    [TestMethod]
    public void SvgIconReferenceUsesLocalAssetAndMeaningfulAlt()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals/svg-icon");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("SvgIcon", app.Find("h1").TextContent.Trim()));

        IReadOnlyList<AngleSharp.Dom.IElement> icons = app.FindAll("#svg-icon-sizes img");
        Assert.AreEqual(3, icons.Count);
        Assert.IsTrue(icons.All(icon => icon.GetAttribute("src") == "icons/check.svg"));
        CollectionAssert.AreEqual(new[] { "", "Task complete", "" }, icons.Select(icon => icon.GetAttribute("alt")).ToArray());
    }

    [TestMethod]
    public void ShapeReferenceShowsNamedTokenVariants()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/visuals/shape");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Shape", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#shape-tag-variants");
        StringAssert.Contains(example.TextContent, "New");
        StringAssert.Contains(example.TextContent, "Technical");
        StringAssert.Contains(example.TextContent, "Patch");
        StringAssert.Contains(example.QuerySelector("code")!.TextContent, "ShapeContent");
    }

    [TestMethod]
    public void ReleaseReferenceMatchesRecordedReleaseFacts()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/documentation/release");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Release", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#release-component-example");
        StringAssert.Contains(example.TextContent, "0.1.0");
        StringAssert.Contains(example.TextContent, "2026-07-19");
        StringAssert.Contains(example.TextContent, "Initial beta release of beauo");
    }

    [TestMethod]
    public void ReleaseHistoryRouteRetainsRecordedEntry()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/releases");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => Assert.AreEqual("Release history", app.Find("h1").TextContent.Trim()));

        AngleSharp.Dom.IElement example = app.Find("#release-history");
        StringAssert.Contains(example.TextContent, "0.1.0");
        StringAssert.Contains(example.TextContent, "2026-07-19");
        StringAssert.Contains(example.TextContent, "Initial beta release of beauo");
    }
}