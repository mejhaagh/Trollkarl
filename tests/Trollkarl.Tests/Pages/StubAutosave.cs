using Microsoft.JSInterop;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class StubAutosave(RestoreResult<WorkingCopy> restored) : IAutosave<WorkingCopy>
{
    public WorkingCopy? StoredWorkingCopy { get; private set; }

    public int StoreCount { get; private set; }

    public bool IsStorageFailing { get; set; }

    public Task<RestoreResult<WorkingCopy>> Restore()
        => IsStorageFailing
            ? Task.FromException<RestoreResult<WorkingCopy>>(new JSException("Storage is blocked."))
            : Task.FromResult(restored);

    public Task Store(WorkingCopy value)
    {
        if (IsStorageFailing)
            return Task.FromException(new JSException("Storage is blocked."));

        StoredWorkingCopy = value;
        StoreCount++;
        return Task.CompletedTask;
    }
}
