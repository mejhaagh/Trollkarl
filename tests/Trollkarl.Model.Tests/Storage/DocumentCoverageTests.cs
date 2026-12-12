using System.Text;
using Trollkarl.Model.Storage;

namespace Trollkarl.Model.Tests.Storage;

/// <summary>
/// Guards against adding something to the document that the serializer doesn't load: a fully filled document must
/// survive saving and loading unchanged.
/// </summary>
internal sealed class DocumentCoverageTests
{
    [Test]
    public async Task LoadingSavedFilledDocumentRestoresEveryValue()
    {
        var serializer = new DocumentSerializer();
        var document = MockRecord.Create<Document>();

        string saved = await Save(serializer, document);
        var loaded = await Load(serializer, saved);

        Assert.That(await Save(serializer, loaded), Is.EqualTo(saved));
    }

    private static async Task<string> Save(DocumentSerializer serializer, Document document)
    {
        using var file = new MemoryStream();
        await serializer.Save(document, file);
        return Encoding.UTF8.GetString(file.ToArray());
    }

    private static async Task<Document> Load(DocumentSerializer serializer, string json)
    {
        using var file = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var result = await serializer.Load(file);
        return result switch
        {
            Loaded loaded => loaded.Document,
            Failed failed => throw new AssertionException(failed.Reason),
        };
    }
}
