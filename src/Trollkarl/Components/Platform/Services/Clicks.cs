using Microsoft.JSInterop;
using System.Reactive;
using System.Reactive.Linq;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Reports clicks anywhere on the page, as seen by the browser.
/// </summary>
public sealed class Clicks(JsModuleFactory moduleFactory)
{
    private readonly JsModule _module = moduleFactory.Create("./js/clicks.js");

    /// <summary>
    /// Emits on every click that is not inside an element with the given class. Subscribing starts listening;
    /// disposing the subscription stops it.
    /// </summary>
    internal IObservable<Unit> Outside(CssClass cssClass)
        => Observable.Create<Unit>(async observer =>
        {
            var listener = DotNetObjectReference.Create(new Listener(observer));
            return await _module.WatchAsync("observeOutside", cssClass.ToSelector(), listener);
        });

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
