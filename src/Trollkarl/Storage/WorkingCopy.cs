using Trollkarl.Model;

namespace Trollkarl.Storage;

/// <summary>
/// The state of the mystery being edited, as it is autosaved.
/// </summary>
public sealed record WorkingCopy(Document Document, FileName FileName, bool HasUnsavedChanges)
{
    public static WorkingCopy Empty { get; } = new(Document.Empty, new NoFileName(), false);
}
