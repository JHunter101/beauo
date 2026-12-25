using Beauo.Services.State;

namespace Beauo.Tests;

[TestClass]
public sealed class SessionActionLogTests
{
    [TestMethod]
    public void ConnectedSourcesCaptureOnlyFutureReportsInOrder()
    {
        var player = new ActionReporter();
        var system = new ActionReporter();
        player.Report("Before", "Not captured");
        using var log = new SessionActionLog();
        int changes = 0;
        log.Changed += () => changes++;
        Assert.IsTrue(log.Connect(player));
        Assert.IsFalse(log.Connect(player));
        Assert.IsTrue(log.Connect(system));

        DateTimeOffset before = DateTimeOffset.UtcNow;
        player.Report("Attack", "Player attacked");
        system.Report("Weather", "Rain started");
        DateTimeOffset after = DateTimeOffset.UtcNow;

        Assert.AreEqual(2, log.Entries.Count);
        Assert.AreEqual("Attack", log.Entries[0].Action);
        Assert.AreEqual("Rain started", log.Entries[1].Summary);
        Assert.IsFalse(log.Entries[0].IsUndo);
        Assert.AreEqual(TimeSpan.Zero, log.Entries[0].Timestamp.Offset);
        Assert.IsTrue(log.Entries[0].Timestamp >= before && log.Entries[0].Timestamp <= after);
        Assert.AreEqual(2, changes);
        Assert.IsTrue(log.Disconnect(player));
        Assert.IsFalse(log.Disconnect(player));
        player.Report("Ignored", "Disconnected");
        Assert.AreEqual(2, log.Entries.Count);
    }

    [TestMethod]
    public void ReportsValidateInputAndLogsAreIndependent()
    {
        var source = new ActionReporter();
        using var first = new SessionActionLog();
        using var second = new SessionActionLog();
        first.Connect(source);
        Assert.ThrowsExactly<ArgumentException>(() => source.Report(" ", "Summary"));
        Assert.ThrowsExactly<ArgumentException>(() => source.Report("Action", ""));
        source.Report("Action", "Summary");
        Assert.AreEqual(1, first.Entries.Count);
        Assert.AreEqual(0, second.Entries.Count);
    }

    [TestMethod]
    public void RetainsNewestTenThousandAndClearNotifiesOnlyWhenNeeded()
    {
        var source = new ActionReporter();
        using var log = new SessionActionLog();
        log.Connect(source);
        int changes = 0;
        log.Changed += () => changes++;
        for (int i = 0; i < 10_001; i++)
        {
            source.Report("Turn", i.ToString());
        }

        var snapshot = log.Entries;
        Assert.AreEqual(10_000, snapshot.Count);
        Assert.AreEqual("1", snapshot[0].Summary);
        Assert.AreEqual("10000", snapshot[^1].Summary);
        log.Clear();
        log.Clear();
        Assert.AreEqual(0, log.Entries.Count);
        Assert.AreEqual(10_000, snapshot.Count);
        Assert.AreEqual(10_002, changes);
    }

    [TestMethod]
    public void DisposeDisconnectsAndRejectsMutations()
    {
        var source = new ActionReporter();
        var log = new SessionActionLog();
        log.Connect(source);
        log.Dispose();
        source.Report("After", "Not captured");
        Assert.ThrowsExactly<ObjectDisposedException>(() => log.Connect(source));
        Assert.ThrowsExactly<ObjectDisposedException>(() => log.Disconnect(source));
        Assert.ThrowsExactly<ObjectDisposedException>(() => log.Clear());
    }

    [TestMethod]
    public void ConcurrentReportsAndReadsDoNotLoseEntries()
    {
        var source = new ActionReporter();
        using var log = new SessionActionLog();
        log.Connect(source);
        Parallel.For(0, 1000, i =>
        {
            source.Report("Action", i.ToString());
            _ = log.Entries.Count;
        });
        Assert.AreEqual(1000, log.Entries.Count);
        Assert.AreEqual(1000, log.Entries.Select(x => x.Summary).Distinct().Count());
    }
}