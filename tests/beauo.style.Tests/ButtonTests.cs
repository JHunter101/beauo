using AngleSharp.Dom;
using Beauo.Components;
using Bunit;
using Bunit.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ButtonTests
{
    [TestMethod]
    public void AdditionalActionsOpenAndSelectionClosesWithoutInvokingPrimaryAction()
    {
        using var context = new BunitContext();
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
    public void ButtonWithoutAdditionalActionsKeepsSinglePrimaryButton()
    {
        using var context = new BunitContext();
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Submit")
            .Add(button => button.Type, "submit"));

        Assert.AreEqual(1, component.FindAll("button").Count);
        Assert.AreEqual("submit", component.Find("button").GetAttribute("type"));
        Assert.AreEqual(0, component.FindAll("[aria-expanded]").Count);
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
    public void LoadingButtonShowsIndicatorWithoutReplacingItsLabel()
    {
        using var context = new BunitContext();
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save")
            .Add(button => button.IsLoading, true));

        Assert.AreEqual("Save", component.Find("button").TextContent.Trim());
        Assert.IsNotNull(component.Find("button[aria-busy='true'] .button-spinner[aria-hidden='true']"));
        component.Render(parameters => parameters.Add(button => button.IsLoading, false));
        Assert.AreEqual(0, component.FindAll(".button-spinner").Count);
    }

    [TestMethod]
    public void EscapeAndOutsideClickCloseTheActions()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save")
            .Add(button => button.AdditionalActionsLabel, "More save actions")
            .Add(button => button.AdditionalActions, builder => builder.AddMarkupContent(0, "<button type='button'>Copy</button>")));

        component.Find("button[aria-expanded]").Click();
        IElement toggle = component.Find("button[aria-expanded]");
        Assert.AreEqual("More save actions", toggle.GetAttribute("aria-label"));
        Assert.AreEqual(toggle.GetAttribute("aria-controls"), component.Find("[role=group]").Id);
        component.Find("[role=group] button").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        component.Find("button[aria-expanded]").Click();
        component.Find(".action-backdrop").Click();
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
    }

    [TestMethod]
    public void DisablingOrLoadingClosesAndDisablesBothButtons()
    {
        using var context = new BunitContext();
        IRenderedComponent<Button> component = context.Render<Button>(parameters => parameters
            .Add(button => button.Text, "Save")
            .Add(button => button.AdditionalActions, builder => builder.AddMarkupContent(0, "<button type='button'>Copy</button>")));

        component.Find("button[aria-expanded]").Click();
        component.Render(parameters => parameters.Add(button => button.IsDisabled, true));
        Assert.AreEqual(2, component.FindAll("button:disabled").Count);
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        Assert.AreEqual(0, component.FindAll("[role=group]").Count);
        component.Render(parameters => parameters.Add(button => button.IsDisabled, false).Add(button => button.IsLoading, true));
        Assert.AreEqual(2, component.FindAll("button:disabled").Count);
        Assert.AreEqual("true", component.Find("button[aria-busy]").GetAttribute("aria-busy"));
    }
}