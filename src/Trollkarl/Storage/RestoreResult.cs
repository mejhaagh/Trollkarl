namespace Trollkarl.Storage;

/// <summary>
/// The outcome of restoring an autosave: the working copy, or a failure when the autosave can't be read.
/// </summary>
public readonly union RestoreResult(Restored, RestoreFailed);

public sealed record Restored(WorkingCopy WorkingCopy);

public sealed record RestoreFailed;
