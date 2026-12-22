using Bunit;
using Beauo.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace beauo.style.Tests;

[TestClass]
public sealed class DropdownTests
{
    [TestMethod]
    public void OutsideClickAndEscapeCloseThePanel()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<DropdownTestHost> component = context.Render<DropdownTestHost>();

        component.Find("button[aria-expanded]").Click();
        Assert.AreEqual("true", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        Assert.AreEqual("Close options", component.Find(".dropdown-backdrop").GetAttribute("aria-label"));
        Assert.AreEqual(component.Find("button[aria-expanded]").GetAttribute("aria-controls"), component.Find(".dropdown-panel").Id);

        component.Find(".dropdown-backdrop").Click();
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        Assert.AreEqual(0, component.FindAll(".dropdown-panel").Count);

        component.Find("button[aria-expanded]").Click();
        component.Find(".dropdown-panel").KeyDown("Escape");
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        Assert.AreEqual(0, component.FindAll(".dropdown-panel").Count);
    }

    [TestMethod]
    public void EscapeRestoresFocusToTheTrigger()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        IRenderedComponent<DropdownTestHost> component = context.Render<DropdownTestHost>();

        component.Find("button[aria-expanded]").Click();
        component.Find(".dropdown-panel").KeyDown("Escape");

        Assert.IsTrue(context.JSInterop.Invocations.Any(invocation => invocation.Identifier.Contains("focus", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public void DisabledDropdownCannotBeOpened()
    {
        using var context = new BunitContext();
        IRenderedComponent<DropdownTestHost> component = context.Render<DropdownTestHost>(parameters => parameters
            .Add(host => host.IsDisabled, true));

        Assert.IsTrue(component.Find("button[aria-expanded]").HasAttribute("disabled"));
        component.Find("button[aria-expanded]").Click();
        Assert.AreEqual("false", component.Find("button[aria-expanded]").GetAttribute("aria-expanded"));
        Assert.AreEqual(0, component.FindAll(".dropdown-panel").Count);
    }

    public sealed class DropdownTestHost : ComponentBase
    {
        private bool _isOpen;

        [Parameter]
        public bool IsDisabled { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<Dropdown>(0);
            builder.AddAttribute(1, nameof(Dropdown.TriggerContent), (RenderFragment)(contentBuilder => contentBuilder.AddContent(0, "Open menu")));
            builder.AddAttribute(2, nameof(Dropdown.ChildContent), (RenderFragment)(contentBuilder => contentBuilder.AddContent(0, "Menu contents")));
            builder.AddAttribute(3, nameof(Dropdown.TriggerLabel), "Open menu");
            builder.AddAttribute(4, nameof(Dropdown.TriggerClass), "dropdown-trigger");
            builder.AddAttribute(5, nameof(Dropdown.PanelClass), "dropdown-panel");
            builder.AddAttribute(6, nameof(Dropdown.IsDisabled), IsDisabled);
            builder.AddAttribute(7, nameof(Dropdown.IsOpen), _isOpen);
            builder.AddAttribute(8, nameof(Dropdown.IsOpenChanged), EventCallback.Factory.Create<bool>(this, value => _isOpen = value));
            builder.CloseComponent();
        }
    }
}
