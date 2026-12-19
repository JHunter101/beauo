# Beauo.Style FluentValidation

Install this optional package alongside `beauo.style`:

```shell
dotnet add package beauo.style.FluentValidation
```

Provide a FluentValidation `IValidator<TModel>` instance to the adapter inside
an interactive Blazor `EditForm`. It validates on field changes and awaits all
rules on submit; `OnValidSubmit` runs only after validation succeeds.

```razor
@using Beauo.Components.Settings
@using Beauo.Components.FluentValidation
@using FluentValidation

<EditForm Model="model" OnValidSubmit="Save" OnInvalidSubmit="Invalid">
    <FluentValidationValidator TModel="Profile" Validator="validator" />
    <ValidationSummary Model="model" />
    <Input Label="Name" @bind-Value="model.Name" />
    <Checkbox Label="Accept terms" @bind-Value="model.Accepted" />
    <button type="submit">Save</button>
</EditForm>
<p role="status">@status</p>

@code {
    private readonly Profile model = new();
    private readonly ProfileValidator validator = new();
    private string status = "";

    private void Save() => status = "Saved.";
    private void Invalid(EditContext context) => status = context.IsValidationFaulted()
        ? "Validation could not finish. Please try again."
        : "Correct the errors and try again.";

    private sealed class Profile
    {
        public string Name { get; set; } = "";
        public bool Accepted { get; set; }
    }

    private sealed class ProfileValidator : AbstractValidator<Profile>
    {
        public ProfileValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.")
                .MustAsync(async (name, token) =>
                {
                    await Task.Yield();
                    token.ThrowIfCancellationRequested();
                    return !string.Equals(name, "reserved", StringComparison.OrdinalIgnoreCase);
                }).WithMessage("That name is reserved.");
            RuleFor(x => x.Accepted).Equal(true).WithMessage("Accept the terms.");
        }
    }
}
```

The validator can instead be injected from dependency injection; its lifetime
must remain valid for the form. `@bind-Value` and `@bind-Values` supply the
expressions identifying fields. Field messages appear in an alert below each
Beauo control or fieldset. Use `ValidationSummary Model="model"` for model-level
errors without repeating the field messages; an unfiltered `ValidationSummary`
shows all messages, including those already displayed by the controls.

When using `OnSubmit` instead of `OnValidSubmit`, call and await
`editContext.ValidateAsync()` yourself. Check `IsValidationPending()` to
disable submission during validation, and `IsValidationFaulted()` when a
validator throws or an error path cannot be resolved; a fault is not a valid
submission. Nested property and indexed list failures are associated with
their owning model objects. Model-level failures appear in the summary.
Unsupported failure paths fault validation rather than being silently ignored.

Without this package, Beauo controls remain usable with ordinary two-way
binding and other Blazor validators. FluentValidation is not a dependency of
`beauo.style`.
