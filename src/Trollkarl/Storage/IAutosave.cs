using Trollkarl.Model;

namespace Trollkarl.Storage;

/// <summary>
/// Keeps the working copy of the document in the browser, so a reload or a closed tab doesn't lose it.
/// </summary>
public interface IAutosave
{
    /// <summary>
    /// Gives the autosaved document, or the empty document when there is none or it can't be read.
    /// </summary>
    Task<Document> Restore();

    Task Store(Document document);
}
