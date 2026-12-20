using System.Reactive.Subjects;

namespace Trollkarl.Storage;

/// <summary>
/// A value shared by the parts of the app that need it and autosaved on every change, so it outlives the session.
/// </summary>
public sealed class Persistent<T>(IAutosave<T> autosave, T fallback) : IDisposable
{
    private readonly BehaviorSubject<T> _values = new(fallback);

    /// <summary>
    /// The value, starting with the current one when subscribing.
    /// </summary>
    public IObservable<T> Values => _values;

    /// <summary>
    /// Replaces the value with the autosaved one, or with the fallback when the autosave can't be read.
    /// </summary>
    public async Task Restore()
        => _values.OnNext(await autosave.Restore() switch
        {
            Restored<T> restored => restored.Value,
            RestoreFailed => fallback,
        });

    /// <summary>
    /// Replaces the value and autosaves it, unless it equals the current value.
    /// </summary>
    public Task Change(T value)
    {
        if (EqualityComparer<T>.Default.Equals(value, _values.Value))
            return Task.CompletedTask;

        _values.OnNext(value);
        return autosave.Store(value);
    }

    public void Dispose()
        => _values.Dispose();
}
