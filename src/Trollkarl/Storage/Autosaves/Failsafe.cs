using Microsoft.JSInterop;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves through another autosave, but keeps the app working when the browser's storage fails, for example when
/// the user blocks it: restoring then fails and storing does nothing.
/// </summary>
internal sealed class Failsafe<T>(IAutosave<T> autosave) : IAutosave<T>
{
    public async Task<RestoreResult<T>> Restore()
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

    public async Task Store(T value)
    {
        try
        {
            await autosave.Store(value);
        }
        catch (JSException)
        {
            // the failed call is already logged
        }
    }
}
