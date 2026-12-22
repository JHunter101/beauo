namespace Beauo.Style.Tests;

[TestClass]
public sealed class HeadingLevelTests
{
    [TestMethod]
    public void HeadingUsesCascadedLevelWhenNotSpecified()
    {
        using var context = new BunitContext();
        RenderFragment content = builder =>
        {
            builder.OpenComponent<CascadingValue<int>>(0);
            builder.AddAttribute(1, "Name", "BeauoHeadingLevel");
            builder.AddAttribute(2, "Value", 3);
            builder.AddAttribute(3, "ChildContent", (RenderFragment)(child =>
            {
                child.OpenComponent<Heading>(0);
                child.AddAttribute(1, "ChildContent", (RenderFragment)(text => text.AddContent(0, "Heading")));
                child.CloseComponent();
            }));
            builder.CloseComponent();
        };

        var rendered = context.Render(content);
        rendered.Find("h3").TextContent.ShouldBe("Heading");
    }

    [TestMethod]
    public void NestedScopesSetLevelsAndRestoreTheParentLevel()
    {
        using var context = new BunitContext();
        RenderFragment content = builder =>
        {
            builder.AddContent(0, HeadingContent("root"));
            builder.AddContent(1, Scope(builder =>
            {
                builder.AddContent(0, HeadingContent("section"));
                builder.AddContent(1, Scope(HeadingContent("nested")));
                builder.AddContent(2, HeadingContent("sibling"));
            }));
        };

        var rendered = context.Render(content);
        rendered.Find("h1#root");
        rendered.Find("h2#section");
        rendered.Find("h3#nested");
        rendered.Find("h2#sibling");
    }

    [TestMethod]
    public void ExplicitHeadingLevelOverridesScopeIncludingLevelOne()
    {
        using var context = new BunitContext();
        var rendered = context.Render(Scope(HeadingContent("override", 1), 4));
        rendered.Find("h1#override");
    }

    [TestMethod]
    public void NestedScopesStayAtLevelSix()
    {
        using var context = new BunitContext();
        var rendered = context.Render(Scope(Scope(HeadingContent("deep")), 6));
        rendered.Find("h6#deep");
    }

    [TestMethod]
    public void ChangingScopeLevelUpdatesNestedHeadings()
    {
        using var context = new BunitContext();
        IRenderedComponent<HeadingScope> rendered = context.Render<HeadingScope>(parameters => parameters
            .Add(component => component.Level, 2)
            .Add(component => component.ChildContent, Scope(HeadingContent("nested"))));
        rendered.Find("h3#nested");

        rendered.Render(parameters => parameters.Add(component => component.Level, 4));
        rendered.Find("h5#nested");
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(7)]
    public void ScopeRejectsLevelsOutsideOneThroughSix(int level)
    {
        using var context = new BunitContext();
        Should.Throw<ArgumentOutOfRangeException>(() => context.Render<HeadingScope>(parameters => parameters
            .Add(component => component.Level, level)
            .Add(component => component.ChildContent, HeadingContent("invalid"))));
    }

    [TestMethod]
    public void HeadingDocumentationShowsScopeParametersAndAutomaticExample()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddBeauoToasts();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo("/components/typography/heading");

        IRenderedComponent<App> app = context.Render<App>();
        app.Find("#heading-scopes h3").TextContent.Trim().ShouldBe("Section heading");
        app.Find("#heading-scopes h4").TextContent.Trim().ShouldBe("Nested heading");
        app.Find("code[data-component='HeadingScope'][data-parameter='Level']");
    }

    private static RenderFragment HeadingContent(string id, int? level = null) => builder =>
    {
        builder.OpenComponent<Heading>(0);
        builder.AddAttribute(1, "id", id);
        if (level.HasValue)
        {
            builder.AddAttribute(2, "Level", level.Value);
        }
        builder.AddAttribute(3, "ChildContent", (RenderFragment)(child => child.AddContent(0, id)));
        builder.CloseComponent();
    };

    private static RenderFragment Scope(RenderFragment content, int? level = null) => builder =>
    {
        builder.OpenComponent<HeadingScope>(0);
        if (level.HasValue)
        {
            builder.AddAttribute(1, "Level", level.Value);
        }
        builder.AddAttribute(2, "ChildContent", content);
        builder.CloseComponent();
    };
}
