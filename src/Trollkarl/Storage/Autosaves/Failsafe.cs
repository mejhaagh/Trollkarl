using Microsoft.JSInterop;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves through another autosave, but keeps the app working when the browser's storage fails, for example when
/// the user blocks it: restoring then fails and storing does nothing.
/// </summary>
internal sealed class Failsafe(IAutosave autosave) : IAutosave
{
    public async Task<RestoreResult> Restore()
    {
        try
        {
            return await autosave.Restore();
        }
        catch (JSException)
        {
            return new RestoreFailed();
        }
    }

    public async Task Store(WorkingCopy workingCopy)
    {
        try
        {
            await autosave.Store(workingCopy);
        }
        catch (JSException)
        {
            // the failed call is already logged
        }
    }
}
