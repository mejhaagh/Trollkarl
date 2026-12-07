using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Microsoft.JSInterop;
using Trollkarl.Components.Platform.Types;
#pragma warning disable BL0016

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Reports clicks anywhere on the page, as seen by the browser.
/// </summary>
public sealed class Clicks(IJSRuntime jsRuntime)
{
    private const string ModulePath = "./js/clicks.js";

    private readonly Task<IJSObjectReference> _module = jsRuntime
        .InvokeAsync<IJSObjectReference>("import", ModulePath)
        .AsTask();

    /// <summary>
    /// Emits on every click that is not inside an element with the given class. Subscribing starts listening;
    /// disposing the subscription stops it.
    /// </summary>
    internal IObservable<Unit> Outside(CssClass cssClass)
        => Observable.Create<Unit>(async observer =>
        {
            var module = await _module;
            var listener = DotNetObjectReference.Create(new Listener(observer));
            var watcher = await module.InvokeAsync<IJSObjectReference>("observeOutside", cssClass.ToSelector(), listener);
            return Disposable.Create(() => _ = Disconnect(watcher));
        });

    private static async Task Disconnect(IJSObjectReference watcher)
    {
        await watcher.InvokeVoidAsync("disconnect");
        await watcher.DisposeAsync();
    }

    /// <summary>
    /// The object the browser calls back on when a click happens.
    /// </summary>
    private sealed class Listener(IObserver<Unit> clicks)
    {
        [JSInvokable]
        public void OnClick()
            => clicks.OnNext(Unit.Default);
    }
}
