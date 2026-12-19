using System.Collections;
using System.Reflection;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Beauo;

public sealed class FluentValidationValidator<TModel> : ComponentBase, IDisposable where TModel : class
{
    [CascadingParameter] private EditContext? CascadedEditContext { get; set; }
    [Parameter, EditorRequired] public IValidator<TModel> Validator { get; set; } = default!;

    private EditContext? _context;
    private ValidationMessageStore? _messages;
    private long _revision;
    private long _formRevision;
    private readonly Dictionary<FieldIdentifier, long> _fieldRevisions = [];
    private bool _disposed;

    protected override void OnParametersSet()
    {
        EditContext context = CascadedEditContext ?? throw new InvalidOperationException("FluentValidationValidator must be inside an EditForm.");
        if (context.Model is not TModel)
        {
            throw new InvalidOperationException($"The form model must be assignable to {typeof(TModel).Name}.");
        }

        ArgumentNullException.ThrowIfNull(Validator);

        if (_context == context)
        {
            return;
        }

        Detach();
        _context = context;
        _messages = new ValidationMessageStore(context);
        context.OnFieldChanged += OnFieldChanged;
        context.OnValidationRequested += OnValidationRequested;
    }

    private void OnFieldChanged(object? sender, FieldChangedEventArgs args)
    {
        EditContext context = _context!;
        ++_revision;
        _fieldRevisions.TryGetValue(args.FieldIdentifier, out long previous);
        long revision = previous + 1;
        _fieldRevisions[args.FieldIdentifier] = revision;
        long formRevision = _formRevision;
        context.RegisterAsyncFieldValidator(args.FieldIdentifier,
            token => ValidateFieldAsync(context, args.FieldIdentifier, revision, formRevision, token));
    }

    private void OnValidationRequested(object? sender, ValidationRequestedEventArgs args)
    {
        EditContext context = _context!;
        long revision = ++_revision;
        ++_formRevision;
        args.AddAsyncValidator(token => ValidateFormAsync(context, revision, token));
    }

    private async Task ValidateFieldAsync(EditContext context, FieldIdentifier field, long revision, long formRevision, CancellationToken token)
    {
        ValidationResult result = await Validator.ValidateAsync((TModel)context.Model, token);
        token.ThrowIfCancellationRequested();
        if (_disposed || context != _context || formRevision != _formRevision ||
            !_fieldRevisions.TryGetValue(field, out long current) || revision != current)
        {
            return;
        }

        (FieldIdentifier Field, string Message)[] failures = MapFailures(context.Model, result).Where(entry => entry.Field.Equals(field)).ToArray();
        _messages!.Clear(field);
        foreach ((FieldIdentifier Field, string Message) in failures)
        {
            _messages.Add(field, Message);
        }

        context.NotifyValidationStateChanged();
    }

    private async Task ValidateFormAsync(EditContext context, long revision, CancellationToken token)
    {
        ValidationResult result = await Validator.ValidateAsync((TModel)context.Model, token);
        token.ThrowIfCancellationRequested();
        if (_disposed || context != _context || revision != _revision)
        {
            throw new InvalidOperationException("Form values changed during validation. Submit the form again.");
        }

        (FieldIdentifier Field, string Message)[] failures = MapFailures(context.Model, result).ToArray();
        _messages!.Clear();
        foreach ((FieldIdentifier Field, string Message) in failures)
        {
            _messages.Add(Field, Message);
        }

        context.NotifyValidationStateChanged();
    }

    private static IEnumerable<(FieldIdentifier Field, string Message)> MapFailures(object model, ValidationResult result)
    {
        foreach (ValidationFailure? failure in result.Errors)
        {
            yield return (ResolveField(model, failure.PropertyName), failure.ErrorMessage);
        }
    }

    private static FieldIdentifier ResolveField(object model, string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return new FieldIdentifier(model, string.Empty);
        }

        object current = model;
        string[] segments = path.Split('.');
        for (int i = 0; i < segments.Length; i++)
        {
            string segment = segments[i];
            int bracket = segment.IndexOf('[');
            string name = bracket < 0 ? segment : segment[..bracket];
            if (string.IsNullOrEmpty(name))
            {
                throw new InvalidOperationException($"Cannot resolve validation path '{path}'.");
            }

            PropertyInfo? property = current.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
            if (property is null || property.GetIndexParameters().Length != 0)
            {
                throw new InvalidOperationException($"Cannot resolve validation path '{path}'.");
            }

            if (i == segments.Length - 1 && bracket < 0)
            {
                return new FieldIdentifier(current, name);
            }

            current = property.GetValue(current) ?? throw new InvalidOperationException($"Cannot resolve validation path '{path}'.");
            while (bracket >= 0)
            {
                int end = segment.IndexOf(']', bracket + 1);
                if (end < 0 || !int.TryParse(segment.AsSpan(bracket + 1, end - bracket - 1), out int index) ||
                    current is not IList list || index < 0 || index >= list.Count)
                {
                    throw new InvalidOperationException($"Cannot resolve validation path '{path}'.");
                }

                if (i == segments.Length - 1 && end + 1 == segment.Length)
                {
                    return new FieldIdentifier(list, index.ToString(System.Globalization.CultureInfo.InvariantCulture));
                }

                current = list[index] ?? throw new InvalidOperationException($"Cannot resolve validation path '{path}'.");
                if (end + 1 == segment.Length)
                {
                    break;
                }

                if (segment[end + 1] != '[')
                {
                    throw new InvalidOperationException($"Cannot resolve validation path '{path}'.");
                }

                bracket = end + 1;
            }
        }

        throw new InvalidOperationException($"Cannot resolve validation path '{path}'.");
    }

    private void Detach()
    {
        ++_revision;
        if (_context is null)
        {
            return;
        }

        _context.OnFieldChanged -= OnFieldChanged;
        _context.OnValidationRequested -= OnValidationRequested;
        _messages?.Clear();
        _context.NotifyValidationStateChanged();
        _context = null;
        _messages = null;
    }

    public void Dispose()
    {
        _disposed = true;
        Detach();
    }
}