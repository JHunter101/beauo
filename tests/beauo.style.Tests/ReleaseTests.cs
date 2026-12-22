using Beauo.Components.Documentation;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ReleaseTests
{
    [TestMethod]
    public void VersionParameterRendersReleaseVersion()
    {
        using var context = new BunitContext();

        IRenderedComponent<Release> release = context.Render<Release>(parameters => parameters
            .Add(component => component.Version, "1.2.3")
            .Add(component => component.Major, 9)
            .Add(component => component.Minor, 9)
            .Add(component => component.Patch, 9)
            .Add(component => component.Date, new DateOnly(2026, 7, 19))
            .Add(component => component.Overview, builder => builder.AddContent(0, "Initial beta release.")));

        IElement entry = release.Find("[data-release-entry] article");
        Assert.AreEqual("Release 1.2.3", entry.QuerySelector("h2")?.TextContent.Trim());
        Assert.IsTrue(entry.TextContent.Contains("2026-07-19", StringComparison.Ordinal));
        Assert.IsTrue(entry.TextContent.Contains("Initial beta release.", StringComparison.Ordinal));
    }

    [TestMethod]
    public void MajorMinorAndPatchParametersRemainSupported()
    {
        using var context = new BunitContext();

        IRenderedComponent<Release> release = context.Render<Release>(parameters => parameters
            .Add(component => component.Major, 2)
            .Add(component => component.Minor, 4)
            .Add(component => component.Patch, 6)
            .Add(component => component.Date, new DateOnly(2026, 8, 1)));

        Assert.AreEqual("Release 2.4.6", release.Find("h2").TextContent.Trim());
    }

    [TestMethod]
    public void TimelineTitleCanBeCustomized()
    {
        using var context = new BunitContext();

        IRenderedComponent<ReleaseNotesTimeline> timeline = context.Render<ReleaseNotesTimeline>(parameters => parameters
            .Add(component => component.Title, "Product updates")
            .AddChildContent("<p>No entries yet.</p>"));

        Assert.AreEqual("Product updates", timeline.Find("h1").TextContent.Trim());
    }
}
