using Bunit;
using FluentValidation;
using Microsoft.AspNetCore.Components.Forms;

namespace Beauo.Style.Tests;

[TestClass]
public sealed class FluentValidationTests
{
    [TestMethod]
    public async Task SubmitWaitsForAsyncValidationAndPublishesErrors()
    {
        using var context = new BunitContext();
        var model = new Model();
        var editContext = new EditContext(model);
        var gate = new TaskCompletionSource<bool>();
        var validator = new ModelValidator(gate.Task);
        context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, validator));

        Task<bool> validation = editContext.ValidateAsync();
        Assert.IsFalse(validation.IsCompleted);
        gate.SetResult(false);
        Assert.IsFalse(await validation);
        CollectionAssert.Contains(editContext.GetValidationMessages(new FieldIdentifier(model, nameof(Model.Name))).ToArray(), "Name unavailable");
    }

    [TestMethod]
    public void ChangesToDifferentFieldsBothPublishTheirOwnErrors()
    {
        using var context = new BunitContext();
        var model = new Model();
        var editContext = new EditContext(model);
        var gate = new TaskCompletionSource<bool>();
        IRenderedComponent<FluentValidationValidator<Model>> component = context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, new TwoFieldValidator(gate.Task)));
        var name = new FieldIdentifier(model, nameof(Model.Name));
        var other = new FieldIdentifier(model, nameof(Model.Other));
        editContext.NotifyFieldChanged(name);
        editContext.NotifyFieldChanged(other);
        gate.SetResult(true);

        component.WaitForAssertion(() =>
        {
            CollectionAssert.Contains(editContext.GetValidationMessages(name).ToArray(), "Name required");
            CollectionAssert.Contains(editContext.GetValidationMessages(other).ToArray(), "Other required");
        });
    }

    [TestMethod]
    public async Task ValidationMapsNestedAndModelErrorsWithoutClearingOtherValidators()
    {
        using var context = new BunitContext();
        var model = new Model { Children = [new Child()] };
        var editContext = new EditContext(model);
        var external = new ValidationMessageStore(editContext);
        external.Add(new FieldIdentifier(model, nameof(Model.Name)), "External");
        context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, new NestedValidator()));

        Assert.IsFalse(await editContext.ValidateAsync());
        CollectionAssert.Contains(editContext.GetValidationMessages(new FieldIdentifier(model.Children[0], nameof(Child.Name))).ToArray(), "Child required");
        CollectionAssert.Contains(editContext.GetValidationMessages(new FieldIdentifier(model, "")).ToArray(), "Model invalid");
        CollectionAssert.Contains(editContext.GetValidationMessages(new FieldIdentifier(model, nameof(Model.Name))).ToArray(), "External");
    }

    [TestMethod]
    public async Task ModelOnlySummaryDoesNotRepeatFieldErrors()
    {
        using var context = new BunitContext();
        var model = new Model { Children = [new Child()] };
        var editContext = new EditContext(model);
        context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, new NestedValidator()));
        var summary = context.Render<ValidationSummary>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Model, model));

        await summary.InvokeAsync(async () => Assert.IsFalse(await editContext.ValidateAsync()));
        summary.WaitForAssertion(() => StringAssert.Contains(summary.Markup, "Model invalid"));
        Assert.IsFalse(summary.Markup.Contains("Child required"));
    }

    [TestMethod]
    public async Task IndexedValueFailureIsAssociatedWithTheCollectionItem()
    {
        using var context = new BunitContext();
        var model = new Model { Names = [""] };
        var editContext = new EditContext(model);
        context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, new IndexedValueValidator()));

        Assert.IsFalse(await editContext.ValidateAsync());
        var field = FieldIdentifier.Create(() => model.Names[0]);
        CollectionAssert.Contains(editContext.GetValidationMessages(field).ToArray(), "Item required");
    }

    [TestMethod]
    public void AnOlderFieldResultCannotReplaceANewerOne()
    {
        using var context = new BunitContext();
        var model = new Model { Name = "old" };
        var editContext = new EditContext(model);
        var oldResult = new TaskCompletionSource<bool>();
        context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, new RaceValidator(oldResult.Task)));
        var field = new FieldIdentifier(model, nameof(Model.Name));

        editContext.NotifyFieldChanged(field);
        model.Name = "new";
        editContext.NotifyFieldChanged(field);
        oldResult.SetResult(false);

        Assert.IsFalse(editContext.GetValidationMessages(field).Any());
        Assert.IsFalse(editContext.IsValidationFaulted(field));
    }

    [TestMethod]
    public async Task UnknownFailurePathFaultsValidationInsteadOfSilentlySucceeding()
    {
        using var context = new BunitContext();
        var model = new Model();
        var editContext = new EditContext(model);
        context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, new UnknownPathValidator()));

        Assert.IsFalse(await editContext.ValidateAsync());
        Assert.IsTrue(editContext.IsValidationFaulted());
    }

    [TestMethod]
    public async Task EditingWhileSubmittingCannotReturnAStaleValidResult()
    {
        using var context = new BunitContext();
        var model = new Model { Name = "old" };
        var editContext = new EditContext(model);
        var gate = new TaskCompletionSource<bool>();
        context.Render<FluentValidationValidator<Model>>(parameters => parameters
            .AddCascadingValue(editContext)
            .Add(x => x.Validator, new RaceValidator(gate.Task)));

        Task<bool> validation = editContext.ValidateAsync();
        model.Name = "new";
        editContext.NotifyFieldChanged(new FieldIdentifier(model, nameof(Model.Name)));
        gate.SetResult(true);

        Assert.IsFalse(await validation);
        Assert.IsTrue(editContext.IsValidationFaulted());
    }

    private sealed class Model
    {
        public string Name { get; set; } = "";
        public string Other { get; set; } = "";
        public List<Child> Children { get; set; } = [];
        public List<string> Names { get; set; } = [];
    }

    private sealed class Child
    {
        public string Name { get; set; } = "";
    }

    private sealed class ModelValidator : AbstractValidator<Model>
    {
        public ModelValidator(Task<bool> result)
        {
            RuleFor(x => x.Name).MustAsync(async (_, cancellation) => await result.WaitAsync(cancellation))
                .WithMessage("Name unavailable");
        }
    }

    private sealed class TwoFieldValidator : AbstractValidator<Model>
    {
        public TwoFieldValidator(Task<bool> gate)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name required");
            RuleFor(x => x.Other).NotEmpty().WithMessage("Other required");
            RuleFor(x => x.Name).MustAsync(async (_, cancellation) => await gate.WaitAsync(cancellation));
        }
    }

    private sealed class NestedValidator : AbstractValidator<Model>
    {
        public NestedValidator()
        {
            RuleForEach(x => x.Children).ChildRules(child =>
                child.RuleFor(x => x.Name).NotEmpty().WithMessage("Child required"));
            RuleFor(x => x).Custom((_, validation) => validation.AddFailure("", "Model invalid"));
        }
    }

    private sealed class RaceValidator : AbstractValidator<Model>
    {
        public RaceValidator(Task<bool> oldResult)
        {
            RuleFor(x => x.Name).MustAsync(async (value, _) => value != "old" || await oldResult)
                .WithMessage("Outdated");
        }
    }

    private sealed class UnknownPathValidator : AbstractValidator<Model>
    {
        public UnknownPathValidator() => RuleFor(x => x).Custom((_, validation) =>
            validation.AddFailure("Missing.Property", "Invalid path"));
    }

    private sealed class IndexedValueValidator : AbstractValidator<Model>
    {
        public IndexedValueValidator() => RuleForEach(x => x.Names).NotEmpty().WithMessage("Item required");
    }
}