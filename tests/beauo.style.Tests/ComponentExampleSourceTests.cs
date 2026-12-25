using System.Reflection;
using Web.Client.Components.Documentation;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ComponentExampleSourceTests
{
    [TestMethod]
    public void ExtractMarkupReturnsIndentedChildMarkupAndHandlesGreaterThanInAttributes()
    {
        const string pageSource = """
            <ComponentExample Id="sample" Description="a > b">
                <div>
                    <span>@Value</span>
                </div>
            </ComponentExample>
            """;

        string markup = ComponentExampleSource.ExtractMarkup(pageSource, "sample");

        Assert.AreEqual("<div>\n    <span>@Value</span>\n</div>", markup);
    }

    [TestMethod]
    public void ExtractMarkupRejectsMissingAndDuplicateIds()
    {
        InvalidOperationException missing = Assert.ThrowsExactly<InvalidOperationException>(
            () => ComponentExampleSource.ExtractMarkup("<ComponentExample Id=\"other\">x</ComponentExample>", "sample"));
        StringAssert.Contains(missing.Message, "sample");

        const string duplicates = "<ComponentExample Id=\"sample\">one</ComponentExample><ComponentExample Id=\"sample\">two</ComponentExample>";
        InvalidOperationException duplicate = Assert.ThrowsExactly<InvalidOperationException>(
            () => ComponentExampleSource.ExtractMarkup(duplicates, "sample"));
        StringAssert.Contains(duplicate.Message, "More than one");
    }

    [TestMethod]
    public void ExtractMarkupRejectsDynamicIds()
    {
        const string source = "<ComponentExample Id=\"@exampleId\">dynamic</ComponentExample>";

        InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(
            () => ComponentExampleSource.ExtractMarkup(source, "sample"));

        StringAssert.Contains(exception.Message, "literal Id");
    }

    [TestMethod]
    public void ComponentExamplePagesDoNotContainManualCodeStrings()
    {
        Assembly assembly = typeof(ComponentExampleSource).Assembly;
        string[] legacySources = assembly.GetManifestResourceNames()
            .Where(name => name.Contains(".Pages.", StringComparison.Ordinal)
                && name.EndsWith(".razor", StringComparison.Ordinal))
            .Select(name =>
            {
                using Stream stream = assembly.GetManifestResourceStream(name)
                    ?? throw new InvalidOperationException($"Embedded page '{name}' could not be opened.");
                using var reader = new StreamReader(stream);
                return (Name: name, Source: reader.ReadToEnd());
            })
            .Where(page => page.Source.Contains("<ComponentExample", StringComparison.Ordinal)
                && (page.Source.Contains("Code=\"@", StringComparison.Ordinal)
                    || page.Source.Contains("private const string ", StringComparison.Ordinal)
                        && page.Source.Contains("= \"\"\"", StringComparison.Ordinal)))
            .Select(page => page.Name)
            .ToArray();

        Assert.AreEqual(0, legacySources.Length,
            $"Manual code snippets remain in: {string.Join(", ", legacySources)}");
    }

    [TestMethod]
    public void GetMarkupReadsTheLiveShapeDemoSource()
    {
        string markup = ComponentExampleSource.GetMarkup("shape-tag-variants");

        StringAssert.Contains(markup, "<Heading Level=\"3\">Color tokens</Heading>");
        StringAssert.Contains(markup, "<Shape Type=\"ShapeClass.Tag\"");
    }

    [TestMethod]
    public void GetMarkupResolvesDialogExample()
    {
        string dialogMarkup = ComponentExampleSource.GetMarkup("dialog-example");

        StringAssert.Contains(dialogMarkup, "OnClick=\"OpenDialog\"");
    }
}
