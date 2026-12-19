using Beauo.Types.Style.Base;
using Beauo.Types.Style.Classes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Beauo.Components.Animation;

public abstract class AnimationWrapperBase : ComponentBase, IAsyncDisposable
{
    [Parameter] public EventCallback OnAnimationComplete { get; set; }
    [Parameter, EditorRequired] public int AnimationToken { get; set; }
    [Parameter] public TimeSpan Duration { get; set; } = TimeSpan.FromMilliseconds(500);
    [Parameter] public TimeSpan Stagger { get; set; } = TimeSpan.Zero;
    [Parameter] public int Index { get; set; }
    [Parameter] public bool IsTarget { get; set; } = true;
    [Parameter, EditorRequired] public RenderFragment? ChildContent { get; set; }

    protected abstract string AnimationName { get; }

    protected bool IsAnimating { get; set; }

    protected string WrapperStyle => FormattableString.Invariant(
        $"--{AnimationName}-duration: {(IsAnimating ? _runDuration : Duration.TotalMilliseconds)}ms; --{AnimationName}-stagger-delay: {(IsAnimating ? _runDelay : Index * Stagger.TotalMilliseconds)}ms;");

    protected CssClass? ActiveClass => IsAnimating ? SystemCssClass.Active : null;
    protected ElementReference AnimationElement { get; set; }

    [Inject] private IJSRuntime JS { get; set; } = default!;

    private readonly string _observationId = Guid.NewGuid().ToString("N");
    private Task<IJSObjectReference>? _moduleTask;
    private bool _observing;
    private int _lastToken;
    private double _runDuration;
    private double _runDelay;
    private int _runIndex;
    private bool _disposed;

    protected override void OnParametersSet()
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(Duration, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfLessThan(Stagger, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfNegative(Index);

        if (AnimationToken == _lastToken)
        {
            return;
        }

        if (IsAnimating)
        {
            _lastToken = AnimationToken;
            return;
        }

        if (!IsTarget)
        {
            return;
        }

        _lastToken = AnimationToken;
        _runDuration = Duration.TotalMilliseconds;
        _runDelay = Index * Stagger.TotalMilliseconds;
        _runIndex = Index;
        IsAnimating = true;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed || !IsAnimating || _observing)
        {
            return;
        }

        _observing = true;
        string result;
        try
        {
            _moduleTask ??= JS.InvokeAsync<IJSObjectReference>("import", "./_content/beauo.style/animation.js").AsTask();
            IJSObjectReference module = await _moduleTask;
            if (_disposed)
            {
                return;
            }

            result = await module.InvokeAsync<string>("waitForAnimation", CancellationToken.None, AnimationElement, AnimationName, _observationId);
        }
        catch (JSDisconnectedException) when (_disposed)
        {
            return;
        }
        catch (JSException exception)
        {
            throw new InvalidOperationException("Failed to observe the browser animation.", exception);
        }

        if (_disposed)
        {
            return;
        }

        if (result is not "completed" and not "cancelled")
        {
            throw new InvalidOperationException($"Unexpected animation observation result: {result}");
        }

        int completedIndex = _runIndex;
        IsAnimating = false;
        _observing = false;
        StateHasChanged();
        if (result == "completed")
        {
            await OnAnimationComplete.InvokeAsync(completedIndex);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_moduleTask is null)
        {
            return;
        }

        try
        {
            IJSObjectReference module = await _moduleTask;
            await module.InvokeVoidAsync("cancelAnimation", _observationId);
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
        }

        GC.SuppressFinalize(this);
    }
}