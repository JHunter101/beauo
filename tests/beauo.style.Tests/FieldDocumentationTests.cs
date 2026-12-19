using Beauo.Components.Feedback;
using Beauo.Components.Settings;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Web.Client;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class FieldDocumentationTests
{
    [TestMethod]
    public void FieldExampleUsesLibraryControlWithAssociatedLabel()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/forms/field");

        IRenderedComponent<App> app = context.Render<App>();
        app.WaitForAssertion(() => app.Find("h1").TextContent.Trim().ShouldBe("Field"));

        IRenderedComponent<Checkbox> checkbox = app.FindComponent<Checkbox>();
        IRenderedComponent<Field> field = checkbox.FindComponent<Field>();
        AngleSharp.Dom.IElement row = field.Find(".field-row");
        row.Children[0].TagName.ShouldBe("INPUT");
        row.Children[1].TagName.ShouldBe("LABEL");
        row.Children[1].GetAttribute("for").ShouldBe(row.Children[0].Id);
        row.Children[1].TextContent.Trim().ShouldBe("Receive updates");

        checkbox.Find("input").Change(true);
        checkbox.Find("input").HasAttribute("checked").ShouldBeTrue();
        checkbox.Find("input").Change(false);
        checkbox.Find("input").HasAttribute("checked").ShouldBeFalse();
    }
}
