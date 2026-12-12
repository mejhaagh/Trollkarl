using System.Reactive;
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
        => _module.Watch("observeOutside", cssClass.ToSelector());
}
