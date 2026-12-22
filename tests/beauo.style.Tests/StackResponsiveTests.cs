namespace Beauo.Style.Tests;

[TestClass]
public sealed class StackResponsiveTests
{
    [TestMethod]
    public void DoesNotExposeReverseParameter()
    {
        Assert.IsNull(typeof(StackResponsive).GetProperty("Reverse"));
    }
}
