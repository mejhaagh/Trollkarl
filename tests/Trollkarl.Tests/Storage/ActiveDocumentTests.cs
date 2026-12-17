using Trollkarl.Model;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Storage;

internal sealed class ActiveDocumentTests
{
    private static readonly WorkingCopy Mill = WorkingCopy.Empty with
    {
        Document = Document.Empty with
        {
            Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
        },
        FileName = new KnownFileName("mill.vson")
    };

    [Test]
    public async Task RestoringGivesAutosavedWorkingCopy()
    {
        using ActiveDocumentFixture fixture = new(new Restored(Mill));

        await fixture.ActiveDocument.Restore();

        Assert.That(fixture.WorkingCopy, Is.EqualTo(Mill));
    }

    [Test]
    public async Task RestoringUnreadableAutosaveGivesEmptyWorkingCopy()
    {
        using ActiveDocumentFixture fixture = new(new RestoreFailed());

        await fixture.ActiveDocument.Restore();

        Assert.That(fixture.WorkingCopy, Is.EqualTo(WorkingCopy.Empty));
    }

    [Test]
    public async Task ChangingGivesNewWorkingCopy()
    {
        using ActiveDocumentFixture fixture = new(new Restored(WorkingCopy.Empty));

        await fixture.ActiveDocument.Change(Mill);

        Assert.That(fixture.WorkingCopy, Is.EqualTo(Mill));
    }

    [Test]
    public async Task ChangingAutosavesNewWorkingCopy()
    {
        using ActiveDocumentFixture fixture = new(new Restored(WorkingCopy.Empty));

        await fixture.ActiveDocument.Change(Mill);

        Assert.That(fixture.Autosave.StoredWorkingCopy, Is.EqualTo(Mill));
    }
}
