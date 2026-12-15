using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves through another autosave as busy work, so the app shows that it is busy while autosaving.
/// </summary>
internal sealed class ShownAsBusy(IAutosave autosave, Busy busy) : IAutosave
{
    public async Task<RestoreResult> Restore()
    {
        RestoreResult result = default;
        await busy.Run(async () => result = await autosave.Restore());
        return result;
    }

    public Task Store(WorkingCopy workingCopy)
        => busy.Run(() => autosave.Store(workingCopy));
}
