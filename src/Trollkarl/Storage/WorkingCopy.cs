using Trollkarl.Model;

namespace Trollkarl.Storage;

/// <summary>
/// The document being edited, with the name of the file it was last loaded from or saved to, if any.
/// </summary>
public sealed record WorkingCopy(Document Document, string? FileName)
{
    public static WorkingCopy Empty { get; } = new(Document.Empty, null);
}
