using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves through another autosave, but only once the working copy has stopped changing for the given delay, so a
/// burst of edits is stored once.
/// </summary>
internal sealed class Throttled<T> : IAutosave<T>
{
    private readonly IAutosave<T> _autosave;
    private readonly Subject<T> _changes = new();

    public Throttled(IAutosave<T> autosave, TimeSpan delay, IScheduler scheduler)
    {
        _autosave = autosave;
        _ = _changes
            .Throttle(delay, scheduler)
            .Select(value => Observable.FromAsync(() => autosave.Store(value)))
            .Concat()
            .Subscribe();
    }

    public Task<RestoreResult<T>> Restore()
        => _autosave.Restore();

    public Task Store(T value)
    {
        _changes.OnNext(value);
        return Task.CompletedTask;
    }
}
