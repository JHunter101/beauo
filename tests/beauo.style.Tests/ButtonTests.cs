using Bunit.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ButtonTests
{
    [TestMethod]
    public void AdditionalActionsOpenAndSelectionClosesWithoutInvokingPrimaryAction()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        int primaryClicks = 0;
        int secondaryClicks = 0;
        RenderFragment actions = builder =>
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "type", "button");
            builder.AddAttribute(2, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => secondaryClicks++));
            builder.AddContent(3, "Save a copy");
            builder.CloseElement();
        };
        IRenderedComponent<ContainerFragment> component = context.Render(builder =>
        {
            builder.OpenComponent<Button>(0);
            builder.AddAttribute(1, "Text", "Save");
            builder.AddAttribute(2, "OnClick", EventCallback.Factory.Create<MouseEventArgs>(this, () => primaryClicks++));
            builder.AddAttribute(3, "AdditionalActions", actions);
            builder.CloseComponent();
        });

        Assert.AreEqual(0, component.FindAll("button").Count(button => button.TextContent.Trim() == "Save a copy"));
        IElement toggle = component.Find("button[aria-expanded]");
        Assert.AreEqual("false", toggle.GetAttribute("aria-expanded"));
        toggle.Click();
        Assert.AreEqual("true", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        component.FindAll("button").Single(button => button.TextContent.Trim() == "Save a copy").Click();
        Assert.AreEqual(1, secondaryClicks);
        Assert.AreEqual(0, primaryClicks);
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        component.FindAll("button").Single(button => button.TextContent.Trim() == "Save").Click();
        Assert.AreEqual(1, primaryClicks);
    }

    [TestMethod]
    public void ButtonWithoutAdditionalActionsKeepsSinglePrimaryButtonAndDefaultsToButtonType()
    {
        using var context = new BunitContext();
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Submit"));

        Assert.AreEqual(1, component.FindAll("button").Count);
        Assert.AreEqual("button", component.Find("button").GetAttribute("type"));
        Assert.AreEqual("Submit", component.Find("button").TextContent.Trim());
        Assert.AreEqual(0, component.FindAll("[aria-expanded]").Count);
    }

    [TestMethod]
    public void IconOnlyButtonKeepsAccessibleNameAndRendersIconWithoutVisibleText()
    {
        using var context = new BunitContext();
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Search")
            .Add(button => button.IconOnly, true)
            .Add(button => button.Icon, builder => builder.AddMarkupContent(0, "<svg aria-hidden='true'><path /></svg>")));

        IElement button = component.Find("button");
        Assert.AreEqual("Search", button.GetAttribute("aria-label"));
        Assert.AreEqual(string.Empty, button.TextContent.Trim());
        IElement row = button.QuerySelector("div")!;
        Assert.AreEqual(1, row.Children.Length);
        Assert.AreEqual("svg", row.Children[0].LocalName);
        Assert.AreEqual("true", row.Children[0].GetAttribute("aria-hidden"));
    }

    [TestMethod]
    public async Task IconOnlyLoadingButtonKeepsAccessibleNameWithoutExtraRowChildren()
    {
        using var context = new BunitContext();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Search")
            .Add(button => button.IconOnly, true)
            .Add(button => button.Icon, builder => builder.AddMarkupContent(0, "<svg aria-hidden='true'></svg>"))
            .Add(button => button.OnClick, async _ => await pending.Task));

        Task click = component.Find("button").ClickAsync();
        IElement button = component.Find("button");
        Assert.AreEqual("Search", button.GetAttribute("aria-label"));
        Assert.AreEqual("true", button.GetAttribute("aria-busy"));
        IElement row = button.QuerySelector("div")!;
        Assert.AreEqual(1, row.Children.Length);
        Assert.IsTrue(row.Children[0].ClassList.Contains("button-spinner"));
        pending.SetResult();
        await click;
    }

    [TestMethod]
    public void AdditionalAttributesCanOverrideButtonType()
    {
        using var context = new BunitContext();
        IRenderedComponent<ContainerFragment> component = context.Render(builder =>
        {
            builder.OpenComponent<Button>(0);
            builder.AddAttribute(1, "Text", "Submit");
            builder.AddAttribute(2, "type", "submit");
            builder.CloseComponent();
        });

        Assert.AreEqual("submit", component.Find("button").GetAttribute("type"));
    }

    [TestMethod]
    public void DestructiveVariantAppliesToBothSplitButtonControlsAndCanBeRemoved()
    {
        using var context = new BunitContext();
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Delete")
            .Add(button => button.IsDestructive, true)
            .Add(button => button.AdditionalActions, builder => builder.AddMarkupContent(0, "<button type='button'>Delete all</button>")));

        Assert.AreEqual(2, component.FindAll("button[data-destructive='true']").Count);
        component.Render(parameters => parameters.Add(button => button.IsDestructive, false));
        Assert.AreEqual(0, component.FindAll("button[data-destructive]").Count);
    }

    [TestMethod]
    public async Task AsyncOnClickShowsLoadingUntilCallbackCompletes()
    {
        using var context = new BunitContext();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save")
            .Add(button => button.OnClick, async _ => await pending.Task)
            .Add(button => button.AdditionalActions, builder => builder.AddMarkupContent(0, "<button type='button'>Copy</button>")));

        component.Find("button[aria-expanded]").Click();
        Task click = component.Find(".split-button > button").ClickAsync();
        bool loadingWasShown = component.Find(".split-button > button").GetAttribute("aria-busy") == "true";
        bool bothButtonsWereDisabled = component.FindAll(".split-button button:disabled").Count == 2;
        bool actionsWereClosed = component.Find("button[aria-expanded]").GetAttribute("aria-expanded") == "false";
        pending.SetResult();
        await click;

        Assert.IsTrue(loadingWasShown);
        Assert.IsTrue(bothButtonsWereDisabled);
        Assert.IsTrue(actionsWereClosed);
        Assert.AreEqual("Save", component.Find(".split-button > button").TextContent.Trim());
        Assert.AreEqual(0, component.FindAll(".button-spinner").Count);
    }

    [TestMethod]
    public async Task CanceledOnClickClearsLoadingAndReenablesBothButtons()
    {
        using var context = new BunitContext();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save")
            .Add(button => button.OnClick, async _ => await pending.Task)
            .Add(button => button.AdditionalActions, builder => builder.AddMarkupContent(0, "<button type='button'>Copy</button>")));

        Task click = component.Find(".split-button > button").ClickAsync();
        bool loadingWasShown = component.Find(".split-button > button").GetAttribute("aria-busy") == "true";
        pending.SetCanceled();
        await click;

        Assert.IsTrue(loadingWasShown);
        component.WaitForAssertion(() =>
        {
            Assert.IsNull(component.Find(".split-button > button").GetAttribute("aria-busy"));
            Assert.AreEqual(0, component.FindAll(".split-button button:disabled").Count);
            Assert.AreEqual(0, component.FindAll(".button-spinner").Count);
        });
    }

    [TestMethod]
    public async Task FailedOnClickPropagatesFailure()
    {
        using var context = new BunitContext();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save")
            .Add(button => button.OnClick, async _ =>
            {
                await pending.Task;
                throw new InvalidOperationException("Save failed.");
            }));

        Task click = component.Find("button").ClickAsync();
        bool loadingWasShown = component.Find("button").GetAttribute("aria-busy") == "true";
        pending.SetResult();
        await click;
        Exception exception = await context.Renderer.UnhandledException.WaitAsync(TimeSpan.FromSeconds(2));

        Assert.IsTrue(loadingWasShown);
        Assert.IsInstanceOfType<InvalidOperationException>(exception);
        Assert.AreEqual("Save failed.", exception.Message);
    }

    [TestMethod]
    public async Task MissingOnClickDoesNotLeaveButtonLoading()
    {
        using var context = new BunitContext();
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save"));

        await component.Find("button").ClickAsync();

        Assert.IsNull(component.Find("button").GetAttribute("aria-busy"));
        Assert.IsFalse(component.Find("button").HasAttribute("disabled"));
        Assert.AreEqual(0, component.FindAll(".button-spinner").Count);
    }

    [TestMethod]
    public void EscapeAndOutsideClickCloseTheActions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save")
            .Add(button => button.AdditionalActions, builder => builder.AddMarkupContent(0, "<button type='button'>Copy</button>")));

        component.Find("button[aria-expanded]").Click();
        IElement toggle = component.Find("button[aria-expanded]");
        Assert.AreEqual("More actions", toggle.GetAttribute("aria-label"));
        Assert.AreEqual("More actions", component.Find("[role=group]").GetAttribute("aria-label"));
        Assert.AreEqual(toggle.GetAttribute("aria-controls"), component.Find("[role=group]").Id);
        component.Find("[role=group] button").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        component.Find("button[aria-expanded]").Click();
        component.Find(".dropdown-backdrop").Click();
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
    }

}