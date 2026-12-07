using Microsoft.JSInterop;
using System.Diagnostics.CodeAnalysis;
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
    /// Calls a function the module exports.
    /// </summary>
    public Task<T> InvokeAsync<[DynamicallyAccessedMembers(JsonSerialized)] T>(
        string identifier, params object?[] arguments)
        => Call<T>(module, identifier, arguments);

    /// <summary>
    /// Calls a function the module exports that starts watching something and returns an object with a
    /// "disconnect" function. Disposing the result disconnects it.
    /// </summary>
    public async Task<IDisposable> WatchAsync(string identifier, params object?[] arguments)
    {
        var watcher = await InvokeAsync<IJSObjectReference>(identifier, arguments);
        return Disposable.Create(() => _ = Disconnect(watcher));
    }

    private async Task Disconnect(IJSObjectReference watcher)
    {
        await Call<object?>(Task.FromResult(watcher), "disconnect", []);
        await watcher.DisposeAsync();
    }

    private async Task<T> Call<[DynamicallyAccessedMembers(JsonSerialized)] T>(
        Task<IJSObjectReference> target, string identifier, object?[] arguments)
    {
        try
        {
            var reference = await target;
            return await reference.InvokeAsync<T>(identifier, arguments);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Calling {Identifier} in JavaScript module {ModulePath} failed", identifier, path);
            throw;
        }
    }
}
