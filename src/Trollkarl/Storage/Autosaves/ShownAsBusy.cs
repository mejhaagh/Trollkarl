using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves through another autosave as busy work, so the app shows that it is busy while autosaving.
/// </summary>
internal sealed class ShownAsBusy<T>(IAutosave<T> autosave, Busy busy) : IAutosave<T>
{
    public async Task<RestoreResult<T>> Restore()
    {
        RestoreResult<T> result = default;
        await busy.Run(async () => result = await autosave.Restore());
        return result;
    }

    public Task Store(T value)
        => busy.Run(() => autosave.Store(value));
}
