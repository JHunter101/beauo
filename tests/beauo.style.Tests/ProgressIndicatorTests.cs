using System.Globalization;
using AngleSharp.Dom;
using Beauo.Components.Feedback;
using Bunit;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ProgressIndicatorTests
{
    [TestMethod]
    public void LinearProgressReportsAndUpdatesPercentage()
    {
        using var context = new BunitContext();
        IRenderedComponent<ProgressIndicator> component = context.Render<ProgressIndicator>(parameters => parameters
            .Add(progress => progress.Label, "Upload")
            .Add(progress => progress.Value, 0));

        IElement bar = component.Find("[role=progressbar]");
        Assert.AreEqual("Upload", bar.GetAttribute("aria-label"));
        Assert.AreEqual("0", bar.GetAttribute("aria-valuemin"));
        Assert.AreEqual("100", bar.GetAttribute("aria-valuemax"));
        Assert.AreEqual("0", bar.GetAttribute("aria-valuenow"));
        StringAssert.Contains(component.Find(".progress-indicator-fill").GetAttribute("style")!, "0%");

        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            component.Render(parameters => parameters.Add(progress => progress.Value, 42.5));
            Assert.AreEqual("42.5", component.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
            StringAssert.Contains(component.Find(".progress-indicator-fill").GetAttribute("style")!, "42.5%");
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }

        component.Render(parameters => parameters.Add(progress => progress.Value, 100));
        Assert.AreEqual("100", component.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
        StringAssert.Contains(component.Find(".progress-indicator-fill").GetAttribute("style")!, "100%");
    }

    [TestMethod]
    public void CircularProgressIsIndeterminateAndCanSwitchToLinear()
    {
        using var context = new BunitContext();
        IRenderedComponent<ProgressIndicator> component = context.Render<ProgressIndicator>(parameters => parameters
            .Add(progress => progress.Label, "Loading report")
            .Add(progress => progress.Variant, ProgressIndicatorVariant.Circular));

        IElement indicator = component.Find("[role=progressbar]");
        Assert.AreEqual("Loading report", indicator.GetAttribute("aria-label"));
        Assert.IsNull(indicator.GetAttribute("aria-valuenow"));
        Assert.AreEqual("true", component.Find(".progress-indicator-spinner").GetAttribute("aria-hidden"));

        component.Render(parameters => parameters
            .Add(progress => progress.Variant, ProgressIndicatorVariant.Linear)
            .Add(progress => progress.Value, 25));
        Assert.AreEqual("25", component.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
        Assert.AreEqual(0, component.FindAll(".progress-indicator-spinner").Count);
    }

    [TestMethod]
    public void InvalidParametersAreRejected()
    {
        foreach (double? value in new double?[] { null, -1, 101, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            using var context = new BunitContext();
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => context.Render<ProgressIndicator>(parameters => parameters
                .Add(progress => progress.Label, "Upload")
                .Add(progress => progress.Value, value)));
        }

        using var circularContext = new BunitContext();
        Assert.ThrowsExactly<ArgumentException>(() => circularContext.Render<ProgressIndicator>(parameters => parameters
            .Add(progress => progress.Label, "Loading")
            .Add(progress => progress.Variant, ProgressIndicatorVariant.Circular)
            .Add(progress => progress.Value, 1)));

        using var variantContext = new BunitContext();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => variantContext.Render<ProgressIndicator>(parameters => parameters
            .Add(progress => progress.Label, "Loading")
            .Add(progress => progress.Variant, (ProgressIndicatorVariant)99)));
    }

    [TestMethod]
    public void MissingAccessibleLabelIsRejected()
    {
        foreach (string? label in new[] { "", " " })
        {
            using var context = new BunitContext();
            Assert.ThrowsExactly<ArgumentException>(() => context.Render<ProgressIndicator>(parameters => parameters
                .Add(progress => progress.Label, label)
                .Add(progress => progress.Value, 0)));
        }
    }
}