using System.Reactive;
using System.Reactive.Subjects;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Runs work the user has to wait for, and announces each run to whoever shows that the app is busy.
/// </summary>
public sealed class Busy
{
    private readonly Subject<IObservable<Unit>> _runs = new();

    /// <summary>
    /// Emits each run as it starts, before its work begins. A run completes when its work is done, or fails with
    /// the work's exception.
    /// </summary>
    public IObservable<IObservable<Unit>> Runs => _runs;

    public async Task Run(Func<Task> work)
    {
        using Subject<Unit> run = new();
        _runs.OnNext(run);
        try
        {
            await work();
            run.OnCompleted();
        }
        catch (Exception failure)
        {
            run.OnError(failure);
            throw;
        }
    }
}
