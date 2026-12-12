using Trollkarl.Model;
using Trollkarl.Model.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class StubDocumentSerializer : IDocumentSerializer
{
    public Document? SavedDocument { get; private set; }

    public Task Save(Document document, Stream target)
    {
        SavedDocument = document;
        return Task.CompletedTask;
    }

    public Task<LoadResult> Load(Stream source)
        => Task.FromResult<LoadResult>(new Loaded(Document.Empty));
}
