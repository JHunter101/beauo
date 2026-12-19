using Beauo.Components.Settings;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class ValidationAlertTests
{
    [TestMethod]
    [DataRow("Input")]
    [DataRow("Checkbox")]
    [DataRow("Switch")]
    [DataRow("Select")]
    [DataRow("CheckboxGroup")]
    [DataRow("RadioGroup")]
    [DataRow("MultiSelect")]
    public void ErrorsAppearOnceInAnAlertAfterTheControlAndClear(string kind)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var model = new Model();
        var editContext = new EditContext(model);
        var messages = new ValidationMessageStore(editContext);
        bool group = kind is "CheckboxGroup" or "RadioGroup" or "MultiSelect";
        var field = kind switch
        {
            "Checkbox" or "Switch" => FieldIdentifier.Create(() => model.Accepted),
            "CheckboxGroup" or "MultiSelect" => FieldIdentifier.Create(() => model.Items),
            _ => FieldIdentifier.Create(() => model.Name)
        };
        IRenderedComponent<IComponent> component = kind switch
        {
            "Input" => context.Render<Input>(p => p.AddCascadingValue(editContext).Add(x => x.Label, "Name").Add(x => x.ValueExpression, () => model.Name)),
            "Checkbox" => context.Render<Checkbox>(p => p.AddCascadingValue(editContext).Add(x => x.Label, "Accept").Add(x => x.ValueExpression, () => model.Accepted)),
            "Switch" => context.Render<Switch>(p => p.AddCascadingValue(editContext).AddChildContent("Accept").Add(x => x.ValueExpression, () => model.Accepted)),
            "Select" => context.Render<Select<string>>(p => p.AddCascadingValue(editContext).Add(x => x.Label, "Name").Add(x => x.Options, new[] { "One" }).Add(x => x.ValueExpression, () => model.Name)),
            "CheckboxGroup" => context.Render<CheckboxGroup<string>>(p => p.AddCascadingValue(editContext).Add(x => x.Label, "Items").Add(x => x.Values, model.Items).Add(x => x.Options, new[] { "One" }).Add(x => x.ValuesExpression, () => model.Items)),
            "RadioGroup" => context.Render<RadioGroup<string>>(p => p.AddCascadingValue(editContext).Add(x => x.Label, "Name").Add(x => x.Options, new[] { "One" }).Add(x => x.ValueExpression, () => model.Name)),
            "MultiSelect" => context.Render<MultiSelect<string>>(p => p.AddCascadingValue(editContext).Add(x => x.Label, "Items").Add(x => x.Values, model.Items).Add(x => x.Options, new[] { "One" }).Add(x => x.ValuesExpression, () => model.Items)),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        Assert.AreEqual(0, component.FindAll("[role=alert]").Count);
        messages.Add(field, "First error");
        messages.Add(field, "Second error");
        editContext.NotifyValidationStateChanged();

        var control = component.Find(group ? "fieldset" : kind == "Switch" ? "label.switch" : kind == "Select" ? ".row" : ".field");
        var errorContainer = control.NextElementSibling;
        Assert.IsNotNull(errorContainer);
        var alert = errorContainer.QuerySelector("[role=alert]");
        Assert.IsNotNull(alert);
        StringAssert.Contains(alert.TextContent, "First error");
        StringAssert.Contains(alert.TextContent, "Second error");
        Assert.AreEqual(1, component.FindAll("[role=alert]").Count);
        var described = group ? control : component.Find(kind == "Select" ? "button[aria-haspopup]" : "input");
        Assert.AreEqual("true", described.GetAttribute("aria-invalid"));
        CollectionAssert.Contains(described.GetAttribute("aria-describedby")!.Split(' '), errorContainer.Id);

        messages.Clear();
        editContext.NotifyValidationStateChanged();
        Assert.AreEqual(0, component.FindAll("[role=alert]").Count);
        Assert.IsNull(component.Find(group ? "fieldset" : kind == "Select" ? "button[aria-haspopup]" : "input").GetAttribute("aria-invalid"));
    }

    private sealed class Model
    {
        public string Name { get; set; } = "";
        public bool Accepted { get; set; }
        public HashSet<string> Items { get; set; } = [];
    }
}
