namespace Trollkarl.Model.Storage;

public interface IDocumentSerializer
{
    Task Save(Document document, Stream target);

    /// <summary>
    /// Reads a document, starting from the empty document: values missing from the source stay empty, and properties
    /// the document doesn't have are dropped. Fails when the source is invalid JSON or a known property has the wrong
    /// shape.
    /// </summary>
    Task<LoadResult> Load(Stream source);
}
