namespace Trollkarl.Storage;

/// <summary>
/// Keeps a value in the browser, so a reload or a closed tab doesn't lose it.
/// </summary>
public interface IAutosave<T>
{
    /// <summary>
    /// Gives the autosaved value, the empty one when there is none, or a failure when it can't be read.
    /// </summary>
    Task<RestoreResult<T>> Restore();

    Task Store(T value);
}
