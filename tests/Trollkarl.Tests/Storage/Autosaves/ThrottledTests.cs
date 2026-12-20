using Microsoft.Reactive.Testing;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class ThrottledTests
{
    [Test]
    public void StoringStoresNothingWhileChangesContinue()
    {
        var fixture = new Fixture();

        fixture.Autosave.Store(WorkingCopy.Empty with { HasUnsavedChanges = true });

        Assert.That(fixture.Inner.StoreCount, Is.Zero);
    }

    [Test]
    public void StoringInQuickSuccessionStoresOnlyLastWorkingCopy()
    {
        var fixture = new Fixture();
        fixture.Autosave.Store(WorkingCopy.Empty with { HasUnsavedChanges = true });
        fixture.Autosave.Store(WorkingCopy.Empty with { FileName = new KnownFileName("mill.vson") });

        fixture.WaitUntilQuiet();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fixture.Inner.StoreCount, Is.EqualTo(1), "stores");
            Assert.That(fixture.Inner.StoredWorkingCopy?.FileName,
                Is.EqualTo((FileName)new KnownFileName("mill.vson")), "stored");
        }
    }

    private sealed class Fixture
    {
        private readonly TestScheduler _scheduler = new();

        public Fixture()
            => Autosave = new Throttled<WorkingCopy>(Inner, TimeSpan.FromMilliseconds(500), _scheduler);

        public StubAutosave Inner { get; } = new(new Restored<WorkingCopy>(WorkingCopy.Empty));

        public Throttled<WorkingCopy> Autosave { get; }

        public void WaitUntilQuiet()
            => _scheduler.Start();
    }
}
