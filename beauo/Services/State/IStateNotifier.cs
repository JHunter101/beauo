namespace Beauo.Services.State;

public interface IStateNotifier
{
    event Action? Changed;
}