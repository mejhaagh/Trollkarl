using System.Reactive.Linq;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Storage;

internal sealed class PersistentTests
{
    [Test]
    public void ValueStartsAsFallback()
    {
        using Fixture fixture = new(new Restored<int>(1), fallback: 7);

        Assert.That(fixture.Value, Is.EqualTo(7));
    }

    [Test]
    public async Task RestoringGivesAutosavedValue()
    {
        using Fixture fixture = new(new Restored<int>(1), fallback: 7);

        await fixture.Persistent.Restore();

        Assert.That(fixture.Value, Is.EqualTo(1));
    }

    [Test]
    public async Task RestoringUnreadableAutosaveGivesFallback()
    {
        using Fixture fixture = new(new RestoreFailed(), fallback: 7);

        await fixture.Persistent.Restore();

        Assert.That(fixture.Value, Is.EqualTo(7));
    }

    [Test]
    public async Task ChangingGivesNewValue()
    {
        using Fixture fixture = new(new Restored<int>(1), fallback: 7);

        await fixture.Persistent.Change(2);

        Assert.That(fixture.Value, Is.EqualTo(2));
    }

    [Test]
    public async Task ChangingAutosavesNewValue()
    {
        using Fixture fixture = new(new Restored<int>(1), fallback: 7);

        await fixture.Persistent.Change(2);

        Assert.That(fixture.Autosave.Stored, Is.EqualTo([2]));
    }

    [Test]
    public async Task ChangingToCurrentValueSkipsAutosave()
    {
        using Fixture fixture = new(new Restored<int>(1), fallback: 7);

        await fixture.Persistent.Change(7);

        Assert.That(fixture.Autosave.Stored, Is.Empty);
    }

    private sealed class Fixture : IDisposable
    {
        public Fixture(RestoreResult<int> autosaved, int fallback)
        {
            Autosave = new StubAutosave(autosaved);
            Persistent = new Persistent<int>(Autosave, fallback);
        }

        public StubAutosave Autosave { get; }

        public Persistent<int> Persistent { get; }

        public int Value => Persistent.Values.FirstAsync().Wait();

        public void Dispose()
            => Persistent.Dispose();
    }

    private sealed class StubAutosave(RestoreResult<int> restored) : IAutosave<int>
    {
        private readonly List<int> _stored = [];

        public IReadOnlyList<int> Stored => _stored;

        public Task<RestoreResult<int>> Restore()
            => Task.FromResult(restored);

        public Task Store(int value)
        {
            _stored.Add(value);
            return Task.CompletedTask;
        }
    }
}
