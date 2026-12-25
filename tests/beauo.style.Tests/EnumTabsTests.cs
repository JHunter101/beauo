namespace Beauo.Style.Tests;

[TestClass]
public sealed class EnumTabsTests
{
    private enum Section { Overview, Details }

    [TestMethod]
    public void ClickingTabReportsItsEnumValue()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<Section?>();
        var component = context.Render<Tabs<Section>>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value))
            .Add(tabs => tabs.ChildContent, builder =>
            {
                builder.OpenComponent<Tab<Section>>(0);
                builder.AddAttribute(1, nameof(Tab<Section>.Id), Section.Overview);
                builder.AddAttribute(2, nameof(Tab<Section>.Label), "Overview");
                builder.AddAttribute(3, nameof(Tab<Section>.ChildContent), (RenderFragment)(child => child.AddContent(0, "Overview content")));
                builder.CloseComponent();
                builder.OpenComponent<Tab<Section>>(4);
                builder.AddAttribute(5, nameof(Tab<Section>.Id), Section.Details);
                builder.AddAttribute(6, nameof(Tab<Section>.Label), "Details");
                builder.AddAttribute(7, nameof(Tab<Section>.ChildContent), (RenderFragment)(child => child.AddContent(0, "Details content")));
                builder.CloseComponent();
            }));

        Assert.AreEqual("true", component.FindAll("[role=tab]")[0].GetAttribute("aria-selected"));
        component.FindAll("[role=tab]")[1].Click();

        Assert.AreEqual("true", component.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
        CollectionAssert.AreEqual(new Section?[] { Section.Details }, changes);
    }

    [TestMethod]
    public async Task RemovingTheLastTabNotifiesNullSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<Section?>();
        var component = context.Render<Tabs<Section>>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.SelectedIdChanged, value => changes.Add(value))
            .Add(tabs => tabs.ChildContent, builder =>
            {
                builder.OpenComponent<Tab<Section>>(0);
                builder.AddAttribute(1, nameof(Tab<Section>.Id), Section.Overview);
                builder.AddAttribute(2, nameof(Tab<Section>.Label), "Overview");
                builder.AddAttribute(3, nameof(Tab<Section>.ChildContent), (RenderFragment)(child => child.AddContent(0, "Content")));
                builder.CloseComponent();
            }));

        component.Render(parameters => parameters.Add(tabs => tabs.ChildContent, _ => { }));
        await component.InvokeAsync(() => component.Instance.SynchronizeOrder([]));

        Assert.AreEqual(0, component.FindAll("[role=tab]").Count);
        CollectionAssert.AreEqual(new Section?[] { null }, changes);
    }

    [TestMethod]
    public void MissingTabIdIsRejectedEvenWhenZeroIsAValidEnumValue()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        Assert.ThrowsExactly<InvalidOperationException>(() => context.Render<Tabs<Section>>(parameters => parameters
            .Add(tabs => tabs.Label, "Sections")
            .Add(tabs => tabs.ChildContent, builder =>
            {
                builder.OpenComponent<Tab<Section>>(0);
                builder.AddAttribute(1, nameof(Tab<Section>.Label), "Overview");
                builder.AddAttribute(2, nameof(Tab<Section>.ChildContent), (RenderFragment)(child => child.AddContent(0, "Content")));
                builder.CloseComponent();
            })));
    }

    [TestMethod]
    public void DocumentationDescribesTabIdsAsEnumValues()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/layout/tabs");

        var app = context.Render<App>();
        var row = app.Find("code[data-component='Tab'][data-parameter='Id']").Closest("tr")!;

        Assert.AreEqual("TTab", row.QuerySelector("code.parameter-type")!.TextContent.Trim());
        StringAssert.Contains(row.QuerySelector("td:nth-child(2)")!.TextContent, "enum");
    }
}
