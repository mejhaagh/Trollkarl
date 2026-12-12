using Microsoft.JSInterop;
using System.Diagnostics.CodeAnalysis;
using System.Reactive;
using System.Reactive.Disposables;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// One of the app's JavaScript modules. Every failed call is logged before it is rethrown, because callers often
/// await it in places that swallow errors.
/// </summary>
internal sealed class JsModule(string path, Task<IJSObjectReference> module, ILogger logger)
{
    private const DynamicallyAccessedMemberTypes JsonSerialized =
        DynamicallyAccessedMemberTypes.PublicConstructors |
        DynamicallyAccessedMemberTypes.PublicFields |
        DynamicallyAccessedMemberTypes.PublicProperties;

    /// <summary>
    /// Calls a function the module exports and returns its result.
    /// </summary>
    public Task<T> InvokeAsync<[DynamicallyAccessedMembers(JsonSerialized)] T>(
        string identifier, params object?[] arguments)
        => Logged(identifier, async () => await (await module).InvokeAsync<T>(identifier, arguments));

    /// <summary>
    /// Calls a function the module exports that returns nothing.
    /// </summary>
    public Task InvokeVoidAsync(string identifier, params object?[] arguments)
        => InvokeVoid(module, identifier, arguments);

    /// <summary>
    /// Calls a function the module exports that starts watching something and returns an object with a
    /// "disconnect" function. Disposing the result disconnects it.
    /// </summary>
    public async Task<IDisposable> WatchAsync(string identifier, params object?[] arguments)
    {
        var watcher = await InvokeAsync<IJSObjectReference>(identifier, arguments);
        return Disposable.Create(() => _ = Disconnect(watcher));
    }

    private Task InvokeVoid(Task<IJSObjectReference> target, string identifier, object?[] arguments)
        => Logged(identifier, async () =>
        {
            await (await target).InvokeVoidAsync(identifier, arguments);
            return Unit.Default;
        });

    private async Task Disconnect(IJSObjectReference watcher)
    {
        await InvokeVoid(Task.FromResult(watcher), "disconnect", []);
        await watcher.DisposeAsync();
    }

    private async Task<T> Logged<T>(string identifier, Func<Task<T>> call)
    {
        try
        {
            return await call();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Calling {Identifier} in JavaScript module {ModulePath} failed", identifier, path);
            throw;
        }
    }
}
