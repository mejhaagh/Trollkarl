using System.Reactive.Linq;
using Trollkarl.Model;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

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
        using Fixture fixture = new(new Restored<WorkingCopy>(Mill));

        await fixture.ActiveDocument.Restore();

        Assert.That(fixture.WorkingCopy, Is.EqualTo(Mill));
    }

    [Test]
    public async Task RestoringUnreadableAutosaveGivesEmptyWorkingCopy()
    {
        using Fixture fixture = new(new RestoreFailed());

        await fixture.ActiveDocument.Restore();

        Assert.That(fixture.WorkingCopy, Is.EqualTo(WorkingCopy.Empty));
    }

    [Test]
    public async Task ChangingGivesNewWorkingCopy()
    {
        using Fixture fixture = new(new Restored<WorkingCopy>(WorkingCopy.Empty));

        await fixture.ActiveDocument.Change(Mill);

        Assert.That(fixture.WorkingCopy, Is.EqualTo(Mill));
    }

    [Test]
    public async Task ChangingAutosavesNewWorkingCopy()
    {
        using Fixture fixture = new(new Restored<WorkingCopy>(WorkingCopy.Empty));

        await fixture.ActiveDocument.Change(Mill);

        Assert.That(fixture.Autosave.StoredWorkingCopy, Is.EqualTo(Mill));
    }

    private sealed class Fixture : IDisposable
    {
        public Fixture(RestoreResult<WorkingCopy> autosaved)
        {
            Autosave = new StubAutosave(autosaved);
            ActiveDocument = new ActiveDocument(Autosave);
        }

        public StubAutosave Autosave { get; }

        public ActiveDocument ActiveDocument { get; }

        public WorkingCopy WorkingCopy => ActiveDocument.WorkingCopies.FirstAsync().Wait();

        public void Dispose()
            => ActiveDocument.Dispose();
    }
}
