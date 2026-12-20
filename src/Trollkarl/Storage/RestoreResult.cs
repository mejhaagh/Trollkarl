namespace Trollkarl.Storage;

/// <summary>
/// The outcome of restoring an autosave: the value, or a failure when the autosave can't be read.
/// </summary>
public readonly union RestoreResult<T>(Restored<T>, RestoreFailed);

public sealed record Restored<T>(T Value);

public sealed record RestoreFailed;
