using Beauo.Services.State;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ActionLogTests
{
    [TestMethod]
    public void RendersEntriesInOrderAndEncodesText()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        using var log = new SessionActionLog();
        var source = new ActionReporter();
        log.Connect(source);
        IRenderedComponent<ActionLog> component = context.Render<ActionLog>(p => p.Add(x => x.Log, log));
        StringAssert.Contains(component.Markup, "No actions yet");
        source.Report("Attack", "<goblin>");
        source.Report("Weather", "Rain");
        component.WaitForAssertion(() => Assert.AreEqual(2, component.FindAll("[data-action-entry]").Count));
        IReadOnlyList<AngleSharp.Dom.IElement> entries = component.FindAll("[data-action-entry]");
        StringAssert.Contains(entries[0].TextContent, "<goblin>");
        Assert.IsNull(entries[0].QuerySelector("goblin"));
        StringAssert.Contains(entries[1].TextContent, "Rain");
        StringAssert.Matches(entries[0].TextContent, new System.Text.RegularExpressions.Regex(@"^\[.+\] Attack <goblin>$"));
        var time = entries[0].QuerySelector("time[datetime]");
        Assert.IsNotNull(time);
        StringAssert.Matches(time.TextContent, new System.Text.RegularExpressions.Regex(@"^\[.+\]$"));
        Assert.AreEqual(2, component.FindAll("ul.list-marker-none[role=list] > li[role=listitem][data-action-entry]").Count);
        Assert.AreEqual(1, component.FindComponents<InlineList>().Count);
    }

    [TestMethod]
    public void ReplacingLogStopsObservingPreviousLog()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        using var first = new SessionActionLog();
        using var second = new SessionActionLog();
        var one = new ActionReporter();
        var two = new ActionReporter();
        first.Connect(one);
        second.Connect(two);
        IRenderedComponent<ActionLog> component = context.Render<ActionLog>(p => p.Add(x => x.Log, first));
        one.Report("First", "Old log");
        component.WaitForAssertion(() => StringAssert.Contains(component.Markup, "Old log"));
        component.Render(p => p.Add(x => x.Log, second));
        one.Report("Ignored", "Stale log");
        two.Report("Second", "New log");
        component.WaitForAssertion(() => StringAssert.Contains(component.Markup, "New log"));
        Assert.IsFalse(component.Markup.Contains("Old log"));
        Assert.IsFalse(component.Markup.Contains("Stale log"));
    }

    [TestMethod]
    public async Task DisposedComponentStopsObservingLog()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        using var log = new SessionActionLog();
        var source = new ActionReporter();
        log.Connect(source);
        IRenderedComponent<ActionLog> component = context.Render<ActionLog>(p => p.Add(x => x.Log, log));
        await component.Instance.DisposeAsync();
        source.Report("Ignored", "After disposal");
        Assert.IsFalse(component.Markup.Contains("After disposal"));
    }

    [TestMethod]
    public void FullHistoryDisplaysNewestEntriesAfterEviction()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        using var log = new SessionActionLog();
        var source = new ActionReporter();
        log.Connect(source);
        for (int i = 0; i < 10_000; i++)
        {
            source.Report("Turn", i.ToString());
        }

        IRenderedComponent<ActionLog> component = context.Render<ActionLog>(p => p.Add(x => x.Log, log));
        source.Report("Turn", "10000");
        component.WaitForAssertion(() =>
        {
            IReadOnlyList<AngleSharp.Dom.IElement> entries = component.FindAll("[data-action-entry]");
            Assert.AreEqual(10_000, entries.Count);
            Assert.AreEqual("Turn 1", entries[0].QuerySelector("span")!.TextContent);
            Assert.AreEqual("Turn 10000", entries[^1].QuerySelector("span")!.TextContent);
        }, TimeSpan.FromSeconds(30));
    }
}