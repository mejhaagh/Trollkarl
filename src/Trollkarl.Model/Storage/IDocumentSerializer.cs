using System.Text.Json;

namespace Trollkarl.Model.Storage;

public interface IDocumentSerializer
{
    Task Save(Document document, Stream target);

    /// <summary>
    /// Reads a document, starting from the empty document: values missing from the source stay empty,
    /// and properties the document doesn't have are dropped.
    /// </summary>
    /// <exception cref="JsonException">The source is invalid JSON or doesn't describe a document.</exception>
    Task<Document> Load(Stream source);
}
