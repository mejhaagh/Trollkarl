namespace Trollkarl.Storage;

/// <summary>
/// Keeps the working copy in the browser, so a reload or a closed tab doesn't lose it.
/// </summary>
public interface IAutosave
{
    /// <summary>
    /// Gives the autosaved working copy, or the empty one when there is none or it can't be read.
    /// </summary>
    Task<WorkingCopy> Restore();

    Task Store(WorkingCopy workingCopy);
}
