using Trollkarl.Model;

namespace Trollkarl.Storage;

/// <summary>
/// The document being edited, with the name of the file it was last loaded from or saved to.
/// </summary>
public sealed record WorkingCopy(Document Document, FileName FileName)
{
    public static WorkingCopy Empty { get; } = new(Document.Empty, new NoFileName());
}
