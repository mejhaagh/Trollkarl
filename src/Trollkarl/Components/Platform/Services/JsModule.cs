using Microsoft.JSInterop;
using System.Diagnostics.CodeAnalysis;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;

// Every interop call goes through Call, whose try/catch the analyzer cannot see inside the lambdas.
#pragma warning disable BL0016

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
        => Call(module, identifier, callee => callee.InvokeAsync<T>(identifier, arguments));

    /// <summary>
    /// Calls a function the module exports that returns nothing.
    /// </summary>
    public Task InvokeVoidAsync(string identifier, params object?[] arguments)
        => InvokeVoid(module, identifier, arguments);

    /// <summary>
    /// Emits whenever the browser notifies about what a watching function of the module watches. The function gets
    /// the arguments plus a listener to call <c>Notify</c> on, and returns an object with a "disconnect" function.
    /// Subscribing starts watching; disposing the subscription disconnects.
    /// </summary>
    public IObservable<Unit> Watch(string identifier, params object?[] arguments)
        => Observable.Create<Unit>(async observer =>
        {
            var listener = DotNetObjectReference.Create(new Listener(observer));
            var watcher = await InvokeAsync<IJSObjectReference>(identifier, [.. arguments, listener]);
            return Disposable.Create(() => _ = Disconnect(watcher));
        });

    private Task<Unit> InvokeVoid(Task<IJSObjectReference> target, string identifier, object?[] arguments)
        => Call(target, identifier, async callee =>
        {
            await callee.InvokeVoidAsync(identifier, arguments);
            return Unit.Default;
        });

    private async Task Disconnect(IJSObjectReference watcher)
    {
        await InvokeVoid(Task.FromResult(watcher), "disconnect", []);
        await watcher.DisposeAsync();
    }

    private async Task<T> Call<T>(Task<IJSObjectReference> target, string identifier,
        Func<IJSObjectReference, ValueTask<T>> call)
    {
        try
        {
            return await call(await target);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Calling {Identifier} in JavaScript module {ModulePath} failed", identifier, path);
            throw;
        }
    }

    /// <summary>
    /// The object the browser calls back on when something watched happens.
    /// </summary>
    private sealed class Listener(IObserver<Unit> notifications)
    {
        [JSInvokable]
        public void Notify()
            => notifications.OnNext(Unit.Default);
    }
}
