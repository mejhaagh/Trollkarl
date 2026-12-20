using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class FailsafeTests
{
    [Test]
    public async Task RestoringGivesWrappedAutosavesResult()
    {
        RestoreResult<WorkingCopy> autosaved = new Restored<WorkingCopy>(WorkingCopy.Empty with { HasUnsavedChanges = true });
        var inner = new StubAutosave(autosaved);
        var autosave = CreateFailsafe(inner);

        var restored = await autosave.Restore();

        Assert.That(restored, Is.EqualTo(autosaved));
    }

    [Test]
    public async Task RestoringFromFailingStorageFails()
    {
        var inner = new StubAutosave(new Restored<WorkingCopy>(WorkingCopy.Empty)) { IsStorageFailing = true };
        var autosave = CreateFailsafe(inner);

        var restored = await autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<WorkingCopy>)new RestoreFailed()));
    }

    [Test]
    public void StoringToFailingStorageDoesNothing()
    {
        var inner = new StubAutosave(new Restored<WorkingCopy>(WorkingCopy.Empty)) { IsStorageFailing = true };
        var autosave = CreateFailsafe(inner);

        Assert.That(() => autosave.Store(WorkingCopy.Empty), Throws.Nothing);
    }

    private static Failsafe<WorkingCopy> CreateFailsafe(StubAutosave inner)
        => new(inner);
}
