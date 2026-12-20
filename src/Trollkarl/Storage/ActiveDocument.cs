using System.Reactive.Subjects;

namespace Trollkarl.Storage;

/// <summary>
/// The working copy the user works on, shared by the views that need it and autosaved on every change.
/// </summary>
public sealed class ActiveDocument(IAutosave<WorkingCopy> autosave) : IDisposable
{
    private readonly BehaviorSubject<WorkingCopy> _workingCopies = new(WorkingCopy.Empty);

    /// <summary>
    /// The working copy, starting with the current one when subscribing.
    /// </summary>
    public IObservable<WorkingCopy> WorkingCopies => _workingCopies;

    /// <summary>
    /// Replaces the working copy with the autosaved one, or with the empty one when the autosave can't be read.
    /// </summary>
    public async Task Restore()
        => _workingCopies.OnNext(await autosave.Restore() switch
        {
            Restored<WorkingCopy> restored => restored.Value,
            RestoreFailed => WorkingCopy.Empty,
        });

    public Task Change(WorkingCopy value)
    {
        _workingCopies.OnNext(value);
        return autosave.Store(value);
    }

    public void Dispose()
        => _workingCopies.Dispose();
}
