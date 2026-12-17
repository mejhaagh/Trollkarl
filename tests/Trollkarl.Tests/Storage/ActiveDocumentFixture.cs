using System.Reactive.Linq;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage;

internal sealed class ActiveDocumentFixture : IDisposable
{
    public ActiveDocumentFixture(RestoreResult autosaved)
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
