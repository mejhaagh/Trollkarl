using Microsoft.JSInterop;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class StubAutosave(RestoreResult restored) : IAutosave
{
    public WorkingCopy? StoredWorkingCopy { get; private set; }

    public int StoreCount { get; private set; }

    public bool IsStorageFailing { get; set; }

    public Task<RestoreResult> Restore()
        => IsStorageFailing
            ? Task.FromException<RestoreResult>(new JSException("Storage is blocked."))
            : Task.FromResult(restored);

    public Task Store(WorkingCopy workingCopy)
    {
        if (IsStorageFailing)
            return Task.FromException(new JSException("Storage is blocked."));

        StoredWorkingCopy = workingCopy;
        StoreCount++;
        return Task.CompletedTask;
    }
}
