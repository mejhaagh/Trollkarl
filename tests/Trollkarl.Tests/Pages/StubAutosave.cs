using Trollkarl.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class StubAutosave(WorkingCopy restored) : IAutosave
{
    public WorkingCopy? StoredWorkingCopy { get; private set; }

    public int StoreCount { get; private set; }

    public Task<WorkingCopy> Restore()
        => Task.FromResult(restored);

    public Task Store(WorkingCopy workingCopy)
    {
        StoredWorkingCopy = workingCopy;
        StoreCount++;
        return Task.CompletedTask;
    }
}
