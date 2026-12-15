using Trollkarl.Model;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class StubAutosave(Document restored) : IAutosave
{
    public Document? StoredDocument { get; private set; }

    public Task<Document> Restore()
        => Task.FromResult(restored);

    public Task Store(Document document)
    {
        StoredDocument = document;
        return Task.CompletedTask;
    }
}
