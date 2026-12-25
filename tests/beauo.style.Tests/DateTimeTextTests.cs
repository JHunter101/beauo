using System.Globalization;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class DateTimeTextTests
{
    [TestMethod]
    public void TimeOnlyUsesTheProvidedFormat()
    {
        using var context = new BunitContext();
        IRenderedComponent<DateTimeText<TimeOnly>> component = context.Render<DateTimeText<TimeOnly>>(parameters => parameters
            .Add(text => text.Value, new TimeOnly(13, 5))
            .Add(text => text.Format, "HH:mm"));

        component.Markup.ShouldContain("13:05");
    }

    [TestMethod]
    public void UsesTheSpecifiedCultureForFormatting()
    {
        using var context = new BunitContext();
        IRenderedComponent<DateTimeText<TimeOnly>> component = context.Render<DateTimeText<TimeOnly>>(parameters => parameters
            .Add(text => text.Value, new TimeOnly(13, 5))
            .Add(text => text.Format, "t")
            .Add(text => text.Culture, CultureInfo.GetCultureInfo("en-US")));

        component.Markup.ShouldContain("1:05 PM");
    }

    [TestMethod]
    public void UsesCurrentCultureWhenCultureIsNotSpecified()
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            using var context = new BunitContext();
            IRenderedComponent<DateTimeText<TimeOnly>> component = context.Render<DateTimeText<TimeOnly>>(parameters => parameters
                .Add(text => text.Value, new TimeOnly(13, 5))
                .Add(text => text.Format, "t"));

            component.Markup.ShouldContain("1:05 PM");
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
