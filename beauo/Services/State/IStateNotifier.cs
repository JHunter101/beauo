namespace Beauo.State;

public interface IStateNotifier
{
    event Action? Changed;
}