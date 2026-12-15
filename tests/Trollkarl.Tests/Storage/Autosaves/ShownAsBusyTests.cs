using Trollkarl.Model;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class ShownAsBusyTests
{
    [Test]
    public async Task RestoringShowsBusy()
    {
        using var fixture = new ShownAsBusyFixture(WorkingCopy.Empty);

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
        using var fixture = new ShownAsBusyFixture(autosaved);

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult)new Restored(autosaved)));
    }

    [Test]
    public async Task StoringShowsBusy()
    {
        using var fixture = new ShownAsBusyFixture(WorkingCopy.Empty);

        await fixture.Autosave.Store(WorkingCopy.Empty);

        Assert.That(fixture.IsBusy, Is.True);
    }

    [Test]
    public async Task StoringStoresThroughWrappedAutosave()
    {
        using var fixture = new ShownAsBusyFixture(WorkingCopy.Empty);
        var changed = WorkingCopy.Empty with { HasUnsavedChanges = true };

        await fixture.Autosave.Store(changed);

        Assert.That(fixture.Inner.StoredWorkingCopy, Is.EqualTo(changed));
    }
}
