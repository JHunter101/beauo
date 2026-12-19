using Beauo.Services.State;

namespace Beauo.Tests;

[TestClass]
public sealed class ObservableStoreActionSourceTests
{
    private sealed class CounterStore : ObservableStore<int>
    {
        public CounterStore(int initial = 0) : base(initial)
        {
        }

        public void Set(int value) => Commit(_ => value, "Set", $"Set to {value}");

        public void ResetTo(int value, bool clearLog) => Reset(value, "Reset", $"Reset to {value}", clearLog);
    }

    [TestMethod]
    public void CapturesCommitUndoAndResetExactlyOnceButNotNoOps()
    {
        var store = new CounterStore();
        store.Set(1);
        using var log = new SessionActionLog();
        log.Connect(store);
        store.Set(1);
        store.Set(2);
        Assert.IsTrue(store.Undo());
        Assert.IsTrue(store.Undo());
        Assert.IsFalse(store.Undo());
        store.ResetTo(4, false);
        store.ResetTo(5, true);

        Assert.AreEqual(5, log.Entries.Count);
        CollectionAssert.AreEqual(new[] { "Set", "Undo", "Undo", "Reset", "Reset" },
            log.Entries.Select(x => x.Action).ToArray());
        Assert.IsTrue(log.Entries[1].IsUndo);
        Assert.AreEqual(store.Log[0], log.Entries[^1]);
        Assert.AreEqual(5, store.State);
        Assert.IsFalse(store.CanUndo);
    }

    [TestMethod]
    public void ImportRestoresSnapshotWithoutReplayingHistory()
    {
        var original = new CounterStore();
        original.Set(1);
        original.Set(2);
        PersistedStorePayload<int> saved = original.ExportSnapshot();
        var target = new CounterStore();
        using var log = new SessionActionLog();
        var system = new ActionReporter();
        log.Connect(target);
        log.Connect(system);
        system.Report("Weather", "Rain");
        int changes = 0;
        target.Changed += () => changes++;

        target.ImportSnapshot(saved);
        Assert.AreEqual(2, target.State);
        CollectionAssert.AreEqual(saved.Log.ToArray(), target.Log.ToArray());
        Assert.AreEqual(1, changes);
        Assert.AreEqual(1, log.Entries.Count);
        Assert.IsTrue(target.Undo());
        Assert.AreEqual(1, target.State);
        Assert.IsTrue(target.Undo());
        Assert.AreEqual(0, target.State);
        Assert.AreEqual(3, log.Entries.Count);
        Assert.AreEqual("Weather", log.Entries[0].Action);
    }

    [TestMethod]
    public void FailingActionSubscriberDoesNotSuppressStoreChangeNotification()
    {
        var store = new CounterStore();
        int changes = 0;
        store.ActionReported += _ => throw new InvalidOperationException("Subscriber failed");
        store.Changed += () => changes++;

        Assert.ThrowsExactly<InvalidOperationException>(() => store.Set(1));
        Assert.AreEqual(1, store.State);
        Assert.AreEqual(1, store.Log.Count);
        Assert.AreEqual(1, changes);
    }
}