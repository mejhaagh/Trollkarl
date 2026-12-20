using Trollkarl.Components.Platform.Services;
using Trollkarl.Model;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class ShownAsBusyTests
{
    [Test]
    public async Task RestoringShowsBusy()
    {
        using var fixture = new Fixture(WorkingCopy.Empty);

        await fixture.Autosave.Restore();

        Assert.That(fixture.IsBusy, Is.True);
    }

    [Test]
    public async Task RestoringGivesWrappedAutosavesWorkingCopy()
    {
        var autosaved = WorkingCopy.Empty with
        {
            Document = Document.Empty with
            {
                Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
            }
        };
        using var fixture = new Fixture(autosaved);

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<WorkingCopy>)new Restored<WorkingCopy>(autosaved)));
    }

    [Test]
    public async Task StoringShowsBusy()
    {
        using var fixture = new Fixture(WorkingCopy.Empty);

        await fixture.Autosave.Store(WorkingCopy.Empty);

        Assert.That(fixture.IsBusy, Is.True);
    }

    [Test]
    public async Task StoringStoresThroughWrappedAutosave()
    {
        using var fixture = new Fixture(WorkingCopy.Empty);
        var changed = WorkingCopy.Empty with { HasUnsavedChanges = true };

        await fixture.Autosave.Store(changed);

        Assert.That(fixture.Inner.StoredWorkingCopy, Is.EqualTo(changed));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly IDisposable _runs;

        public Fixture(WorkingCopy autosaved)
        {
            Inner = new StubAutosave(new Restored<WorkingCopy>(autosaved));
            Busy busy = new();
            Autosave = new ShownAsBusy<WorkingCopy>(Inner, busy);
            _runs = busy.Runs.Subscribe(_ => IsBusy = true);
        }

        public StubAutosave Inner { get; }

        public ShownAsBusy<WorkingCopy> Autosave { get; }

        public bool IsBusy { get; private set; }

        public void Dispose()
            => _runs.Dispose();
    }
}
