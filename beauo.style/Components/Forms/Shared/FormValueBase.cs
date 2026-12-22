using System.Linq.Expressions;
using Microsoft.AspNetCore.Components.Forms;

namespace Beauo.Components.Forms;

public abstract class FormValueBase<TValue> : ComponentBase, IDisposable
{
    [CascadingParameter] private EditContext? CascadedEditContext { get; set; }
    [Parameter] public TValue Value { get; set; } = default!;
    [Parameter] public EventCallback<TValue> ValueChanged { get; set; }
    [Parameter] public Expression<Func<TValue>>? ValueExpression { get; set; }

    private EditContext? _editContext;
    private FieldIdentifier _field;
    private bool _hasField;

    protected string ErrorId { get; } = $"form-error-{Guid.NewGuid():N}";
    protected IEnumerable<string> Errors => _hasField ? _editContext!.GetValidationMessages(_field) : [];
    protected bool HasErrors => Errors.Any();
    protected virtual bool RequiresValueExpression => true;

    protected override void OnParametersSet()
    {
        if (_editContext != CascadedEditContext)
        {
            _editContext?.OnValidationStateChanged -= OnValidationStateChanged;
            _editContext = CascadedEditContext;
            _editContext?.OnValidationStateChanged += OnValidationStateChanged;
        }

        _hasField = _editContext is not null && (ValueExpression is not null || RequiresValueExpression);
        if (_hasField)
        {
            if (ValueExpression is null)
            {
                throw new InvalidOperationException($"{GetType().Name} requires a value expression inside an EditForm. Use @bind-Value.");
            }

            _field = FieldIdentifier.Create(ValueExpression);
        }
    }

    protected async Task SetValueAsync(TValue value)
    {
        await ValueChanged.InvokeAsync(value);
        if (_hasField)
        {
            _editContext!.NotifyFieldChanged(_field);
        }
    }

    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs args)
        => _ = InvokeAsync(StateHasChanged);

    public void Dispose()
    {
        _editContext?.OnValidationStateChanged -= OnValidationStateChanged;
        GC.SuppressFinalize(this);
    }
}