# Beauo

Framework-independent collections, primitives, and services for backend projects.

Install the package with the .NET CLI:

```shell
dotnet add package beauo
```

This package targets .NET 11 and does not depend on ASP.NET Core Components. Blazor components and styling are available separately in `beauo.style`.

## Session action history

`SessionActionLog` collects player-facing actions from connected sources. It
is in-memory only and keeps the latest 10,000 entries, removing the oldest
when full.

```csharp
using Beauo.State;

using var history = new SessionActionLog();
var gameActions = new ActionReporter();
history.Connect(gameActions);

gameActions.Report("Attack", "The player attacked the goblin.");
gameActions.Report("Weather", "Rain started.");
```

Report each action once from game logic. All logs connected to the reporter
receive future reports; connecting does not replay earlier actions. A
connected `ObservableStore<TState>` also reports successful commits, resets,
and undo actions. Importing a snapshot does not replay its saved history.
Avoid reporting the same action through two connected sources.

Create one log per game session or player as appropriate. `Disconnect` stops
capturing a source, `Clear` empties the session history, and disposing the log
disconnects all sources. This history is separate from the store's existing
snapshot log and is not saved with it.
