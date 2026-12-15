using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class ThrottledTests
{
    [Test]
    public void StoringStoresNothingWhileChangesContinue()
    {
        var fixture = new ThrottledFixture();

        fixture.Autosave.Store(WorkingCopy.Empty with { HasUnsavedChanges = true });

        Assert.That(fixture.Inner.StoreCount, Is.Zero);
    }

    [Test]
    public void StoringInQuickSuccessionStoresOnlyLastWorkingCopy()
    {
        var fixture = new ThrottledFixture();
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
}
