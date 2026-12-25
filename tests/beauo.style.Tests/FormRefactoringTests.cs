namespace Beauo.Style.Tests;

[TestClass]
public sealed class FormRefactoringTests
{
    [TestMethod]
    public void FieldsetDoesNotExposeAdditionalAttributesParameter()
    {
        Assert.IsNull(typeof(Fieldset).GetProperty("AdditionalAttributes"));
    }

    [TestMethod]
    public void TextInputDoesNotExposeIdOrLabelContentParameters()
    {
        Assert.IsNull(typeof(TextInput).GetProperty("Id"));
        Assert.IsNull(typeof(TextInput).GetProperty("LabelContent"));

        using var context = new BunitContext();
        IRenderedComponent<TextInput> input = context.Render<TextInput>(parameters => parameters
            .Add(x => x.Label, "Name")
            .AddChildContent("ignored child content"));

        Assert.AreEqual("Name", input.Find("label").TextContent.Trim());
        Assert.IsFalse(string.IsNullOrEmpty(input.Find("input").Id));
        Assert.AreEqual(input.Find("input").Id, input.Find("label").GetAttribute("for"));
    }

    [TestMethod]
    public void CheckboxPlacesInputBeforeLabelWithoutReversingTheRow()
    {
        using var context = new BunitContext();
        IRenderedComponent<Checkbox> checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("Accept"));

        var row = checkbox.Find(".field > div");
        Assert.AreEqual("INPUT", row.Children[0].TagName);
        Assert.AreEqual("LABEL", row.Children[1].TagName);
        Assert.IsFalse(row.ClassList.Contains("reverse"));
        Assert.AreEqual(row.Children[0].Id, row.Children[1].GetAttribute("for"));
    }

    [TestMethod]
    public void SelectLabelTargetsOnlyTheSelect()
    {
        using var context = new BunitContext();
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .Add(x => x.Label, "Fruit")
            .Add(x => x.Value, "Apple")
            .Add(x => x.Options, new[] { "Apple" }));

        var label = component.Find("label");
        var select = component.Find("button[aria-haspopup]");
        Assert.AreEqual(select.Id, label.GetAttribute("for"));
        Assert.IsNull(label.QuerySelector("input"));
        Assert.IsFalse(string.IsNullOrEmpty(select.Id));
    }

    [TestMethod]
    public void FormLabelUsesConsistentGapForEitherControlOrder()
    {
        using var context = new BunitContext();
        IRenderedComponent<FormLabel> directLabel = context.Render<FormLabel>(parameters => parameters
            .Add(x => x.For, "direct")
            .AddChildContent("Direct label"));
        IRenderedComponent<Checkbox> checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("Accept"));
        IRenderedComponent<TextInput> input = context.Render<TextInput>(parameters => parameters
            .Add(x => x.Label, "Name"));

        Assert.IsTrue(directLabel.Find("label").ClassList.Contains("form-label"));
        Assert.IsFalse(directLabel.Find("label").ClassList.Contains("form-label--control-before"));
        Assert.IsTrue(checkbox.Find("label").ClassList.Contains("form-label"));
        Assert.IsTrue(checkbox.Find("label").ClassList.Contains("form-label--control-before"));
        Assert.IsTrue(input.Find("label").ClassList.Contains("form-label"));
        Assert.IsFalse(input.Find("label").ClassList.Contains("form-label--control-before"));
    }

    [TestMethod]
    public void InputAndCheckboxAssociateLabelsWithTheirInputs()
    {
        using var context = new BunitContext();
        IRenderedComponent<TextInput> input = context.Render<TextInput>(parameters => parameters
            .Add(x => x.Label, "Name"));
        IRenderedComponent<Checkbox> checkbox = context.Render<Checkbox>(parameters => parameters
            .AddChildContent("Accept"));

        Assert.AreEqual("Name", input.Find("label").TextContent.Trim());
        Assert.AreEqual(input.Find("input").Id, input.Find("label").GetAttribute("for"));
        Assert.AreEqual("Accept", checkbox.Find("label").TextContent.Trim());
        Assert.AreEqual(checkbox.Find("input").Id, checkbox.Find("label").GetAttribute("for"));
    }

    [TestMethod]
    public void RadioOptionsShareANameButSeparateGroupsDoNot()
    {
        using var context = new BunitContext();
        IRenderedComponent<RadioGroup<string>> first = context.Render<RadioGroup<string>>(parameters => parameters
            .Add(x => x.Label, "First")
            .Add(x => x.Options, new HashSet<string> { "One", "Two" }));
        IRenderedComponent<RadioGroup<string>> second = context.Render<RadioGroup<string>>(parameters => parameters
            .Add(x => x.Label, "Second")
            .Add(x => x.Options, new HashSet<string> { "One" }));
        var radios = first.FindAll("input[type=radio]");
        var name = radios[0].GetAttribute("name");
        Assert.IsFalse(string.IsNullOrEmpty(name));
        Assert.AreEqual(name, radios[1].GetAttribute("name"));
        Assert.AreNotEqual(name, second.Find("input").GetAttribute("name"));
    }

    [TestMethod]
    public void CheckboxGroupPreservesSelectionComparer()
    {
        using var context = new BunitContext();
        HashSet<string>? updated = null;
        IRenderedComponent<CheckboxGroup<string>> component = context.Render<CheckboxGroup<string>>(parameters => parameters
            .Add(x => x.Label, "Options")
            .Add(x => x.Options, new HashSet<string> { "One", "Two" })
            .Add(x => x.Values, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "One" })
            .Add(x => x.ValuesChanged, value => updated = value));

        component.FindAll("input")[1].Change(true);

        Assert.IsNotNull(updated);
        Assert.IsTrue(updated.Contains("one"));
        Assert.AreEqual(2, updated.Count);
    }

    [TestMethod]
    public void InputNotifiesEditContextAndDisplaysFieldErrors()
    {
        using var context = new BunitContext();
        var model = new FormModel();
        var editContext = new EditContext(model);
        var field = FieldIdentifier.Create(() => model.Name);
        var messages = new ValidationMessageStore(editContext);
        IRenderedComponent<TextInput> component = context.Render<TextInput>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Value, model.Name)
            .Add(x => x.ValueExpression, () => model.Name)
            .Add(x => x.ValueChanged, value => model.Name = value)
            .AddChildContent("Name"));

        component.Find("input").Change("Ada");
        Assert.AreEqual("Ada", model.Name);
        Assert.IsTrue(editContext.IsModified(field));

        messages.Add(field, "Name is invalid.");
        editContext.NotifyValidationStateChanged();
        Assert.AreEqual("true", component.Find("input").GetAttribute("aria-invalid"));
        StringAssert.Contains(component.Markup, "Name is invalid.");
    }

    [TestMethod]
    public void CheckboxNotifiesEditContextAndDisplaysFieldErrors()
    {
        using var context = new BunitContext();
        var model = new FormModel();
        var editContext = new EditContext(model);
        var field = FieldIdentifier.Create(() => model.Accepted);
        var messages = new ValidationMessageStore(editContext);
        IRenderedComponent<Checkbox> component = context.Render<Checkbox>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Value, model.Accepted)
            .Add(x => x.ValueExpression, () => model.Accepted)
            .Add(x => x.ValueChanged, value => model.Accepted = value)
            .AddChildContent("Accept"));

        component.Find("input").Change(true);
        Assert.IsTrue(model.Accepted);
        Assert.IsTrue(editContext.IsModified(field));
        messages.Add(field, "Acceptance required.");
        editContext.NotifyValidationStateChanged();
        Assert.AreEqual("true", component.Find("input").GetAttribute("aria-invalid"));
        StringAssert.Contains(component.Markup, "Acceptance required.");
    }

    [TestMethod]
    public void SelectNotifiesEditContextAndDisplaysFieldErrors()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var model = new FormModel { Name = "One" };
        var editContext = new EditContext(model);
        var field = FieldIdentifier.Create(() => model.Name);
        var messages = new ValidationMessageStore(editContext);
        IRenderedComponent<Select<string>> component = context.Render<Select<string>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Label, "Choice")
            .Add(x => x.Value, model.Name)
            .Add(x => x.ValueExpression, () => model.Name)
            .Add(x => x.ValueChanged, value => model.Name = value)
            .Add(x => x.Options, new[] { "One", "Two" }));

        component.Find("button[aria-haspopup]").Click();
        component.FindAll(".select-option")[1].Click();
        Assert.AreEqual("Two", model.Name);
        Assert.IsTrue(editContext.IsModified(field));
        messages.Add(field, "Choose another.");
        editContext.NotifyValidationStateChanged();
        Assert.AreEqual("true", component.Find("button[aria-haspopup]").GetAttribute("aria-invalid"));
        StringAssert.Contains(component.Markup, "Choose another.");
    }

    [TestMethod]
    public void CheckboxGroupNotifiesEditContextForTheSelection()
    {
        using var context = new BunitContext();
        var model = new FormModel();
        var editContext = new EditContext(model);
        var field = FieldIdentifier.Create(() => model.Items);
        IRenderedComponent<CheckboxGroup<string>> component = context.Render<CheckboxGroup<string>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Label, "Items")
            .Add(x => x.Values, model.Items)
            .Add(x => x.ValuesExpression, () => model.Items)
            .Add(x => x.ValuesChanged, value => model.Items = value)
            .Add(x => x.Options, new[] { "One", "Two" }));

        component.Find("input").Change(true);
        Assert.IsTrue(model.Items.Contains("One"));
        Assert.IsTrue(editContext.IsModified(field));
        var messages = new ValidationMessageStore(editContext);
        messages.Add(field, "Choose items.");
        editContext.NotifyValidationStateChanged();
        StringAssert.Contains(component.Markup, "Choose items.");
        Assert.AreEqual("true", component.Find("fieldset").GetAttribute("aria-invalid"));
    }

    [TestMethod]
    public void MultiSelectNotifiesEditContextForTheSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var model = new FormModel();
        var editContext = new EditContext(model);
        var field = FieldIdentifier.Create(() => model.Items);
        IRenderedComponent<MultiSelect<string>> component = context.Render<MultiSelect<string>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Label, "Items")
            .Add(x => x.Values, model.Items)
            .Add(x => x.ValuesExpression, () => model.Items)
            .Add(x => x.ValuesChanged, value => model.Items = value)
            .Add(x => x.Options, new[] { "One", "Two" }));

        component.Find("button[aria-haspopup]").Click();
        component.Find("input[type=checkbox]").Change(true);
        Assert.IsTrue(model.Items.Contains("One"));
        Assert.IsTrue(editContext.IsModified(field));
        var messages = new ValidationMessageStore(editContext);
        messages.Add(field, "Choose items.");
        editContext.NotifyValidationStateChanged();
        Assert.AreEqual("true", component.Find("fieldset").GetAttribute("aria-invalid"));
        StringAssert.Contains(component.Markup, "Choose items.");
    }

    [TestMethod]
    public void RadioGroupNotifiesEditContextForSelection()
    {
        using var context = new BunitContext();
        var model = new FormModel { Name = "One" };
        var editContext = new EditContext(model);
        var field = FieldIdentifier.Create(() => model.Name);
        IRenderedComponent<RadioGroup<string>> component = context.Render<RadioGroup<string>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Label, "Choice")
            .Add(x => x.Value, model.Name)
            .Add(x => x.ValueExpression, () => model.Name)
            .Add(x => x.ValueChanged, value => model.Name = value)
            .Add(x => x.Options, new[] { "One", "Two" }));

        component.FindAll("input")[1].Change(true);
        Assert.AreEqual("Two", model.Name);
        Assert.IsTrue(editContext.IsModified(field));
        var messages = new ValidationMessageStore(editContext);
        messages.Add(field, "Choose another.");
        editContext.NotifyValidationStateChanged();
        StringAssert.Contains(component.Markup, "Choose another.");
        Assert.AreEqual("true", component.Find("fieldset").GetAttribute("aria-invalid"));
    }

    [TestMethod]
    public void SwitchNotifiesEditContextForSelection()
    {
        using var context = new BunitContext();
        var model = new FormModel();
        var editContext = new EditContext(model);
        var field = FieldIdentifier.Create(() => model.Accepted);
        IRenderedComponent<Switch> component = context.Render<Switch>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Value, model.Accepted)
            .Add(x => x.ValueExpression, () => model.Accepted)
            .Add(x => x.ValueChanged, value => model.Accepted = value)
            .AddChildContent("Accept"));
        component.Find("input").Change(true);
        Assert.IsTrue(editContext.IsModified(field));
        var messages = new ValidationMessageStore(editContext);
        messages.Add(field, "Required.");
        editContext.NotifyValidationStateChanged();
        Assert.AreEqual("true", component.Find("input").GetAttribute("aria-invalid"));
        StringAssert.Contains(component.Markup, "Required.");
    }

    private sealed class FormModel
    {
        public string Name { get; set; } = "";
        public bool Accepted { get; set; }
        public HashSet<string> Items { get; set; } = [];
    }
}