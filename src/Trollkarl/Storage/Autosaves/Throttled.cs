using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves through another autosave, but only once the working copy has stopped changing for the given delay, so a
/// burst of edits is stored once.
/// </summary>
internal sealed class Throttled : IAutosave
{
    private readonly IAutosave _autosave;
    private readonly Subject<WorkingCopy> _changes = new();

    public Throttled(IAutosave autosave, TimeSpan delay, IScheduler scheduler)
    {
        _autosave = autosave;
        _ = _changes
            .Throttle(delay, scheduler)
            .Select(workingCopy => Observable.FromAsync(() => autosave.Store(workingCopy)))
            .Concat()
            .Subscribe();
    }

    public Task<RestoreResult> Restore()
        => _autosave.Restore();

    public Task Store(WorkingCopy workingCopy)
    {
        _changes.OnNext(workingCopy);
        return Task.CompletedTask;
    }
}
