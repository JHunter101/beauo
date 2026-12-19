using Beauo.Components.Core.TransitionPage;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class PageTransitionTests
{
    private enum Page
    { First, Second, Third }

    [TestMethod]
    public void RapidNavigationKeepsLatestPageActive()
    {
        using var context = new BunitContext();
        IRenderedComponent<PageTransition<Page>> transition = context.Render<PageTransition<Page>>(parameters => parameters
            .Add(x => x.ActiveKey, Page.First)
            .Add(x => x.ChildContent, Pages()));

        transition.Render(parameters => parameters.Add(x => x.ActiveKey, Page.Second));
        transition.Render(parameters => parameters.Add(x => x.ActiveKey, Page.Third));

        Assert.AreEqual("Third", transition.Find(".page-transition-panel.active").TextContent);
        Assert.AreEqual("Second", transition.Find(".page-transition-panel.exiting").TextContent);
        transition.WaitForAssertion(() => Assert.AreEqual(0, transition.FindAll(".page-transition-panel.exiting").Count), TimeSpan.FromSeconds(3));
        Assert.AreEqual("Third", transition.Find(".page-transition-panel.active").TextContent);
    }

    [TestMethod]
    public void ReversingNavigationUsesBackwardDirection()
    {
        using var context = new BunitContext();
        IRenderedComponent<PageTransition<Page>> transition = context.Render<PageTransition<Page>>(parameters => parameters
            .Add(x => x.ActiveKey, Page.First)
            .Add(x => x.ChildContent, Pages()));

        transition.Render(parameters => parameters.Add(x => x.ActiveKey, Page.Second));
        transition.Render(parameters => parameters.Add(x => x.ActiveKey, Page.First));

        Assert.AreEqual("First", transition.Find(".page-transition-panel.active.backward").TextContent);
        Assert.AreEqual("Second", transition.Find(".page-transition-panel.exiting.backward").TextContent);
    }

    [TestMethod]
    public void HideExitingRemovesPreviousPageImmediately()
    {
        using var context = new BunitContext();
        IRenderedComponent<PageTransition<Page>> transition = context.Render<PageTransition<Page>>(parameters => parameters
            .Add(x => x.ActiveKey, Page.First)
            .Add(x => x.ChildContent, Pages(hideFirst: true)));

        transition.Render(parameters => parameters.Add(x => x.ActiveKey, Page.Second));

        Assert.AreEqual(0, transition.FindAll(".page-transition-panel.exiting").Count);
        Assert.AreEqual("Second", transition.Find(".page-transition-panel.active").TextContent);
    }

    private static RenderFragment Pages(bool hideFirst = false) => builder =>
    {
        AddPage(builder, 0, Page.First, hideFirst);
        AddPage(builder, 10, Page.Second);
        AddPage(builder, 20, Page.Third);
    };

    private static void AddPage(RenderTreeBuilder builder, int sequence, Page page, bool hideExiting = false)
    {
        builder.OpenComponent<PageTransitionPage<Page>>(sequence);
        builder.AddAttribute(sequence + 1, nameof(PageTransitionPage<Page>.Key), page);
        builder.AddAttribute(sequence + 2, nameof(PageTransitionPage<Page>.ChildContent),
            (RenderFragment)(child => child.AddContent(0, page.ToString())));
        builder.AddAttribute(sequence + 3, nameof(PageTransitionPage<Page>.HideExiting), hideExiting);
        builder.CloseComponent();
    }
}