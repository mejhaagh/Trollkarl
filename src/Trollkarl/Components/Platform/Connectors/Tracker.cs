using Microsoft.AspNetCore.Components;
using System.Reactive;
using System.Reactive.Linq;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// Measures anchor positions relative to a lane element in the browser, and watches lanes for resizes.
/// </summary>
public sealed class Tracker(JsModuleFactory moduleFactory)
{
    private readonly JsModule _anchorPositions = moduleFactory.Create("./js/anchor-positions.js");
    private readonly JsModule _resizes = moduleFactory.Create("./js/resizes.js");

    /// <summary>
    /// Emits the measurement once, when subscribed to.
    /// </summary>
    internal IObservable<Measurement> Measure(ElementReference lane, IEnumerable<AnchorId> anchorIds)
        => Observable.FromAsync(() => _anchorPositions.InvokeAsync<Measurement>("measure", lane, anchorIds));

    /// <summary>
    /// Emits whenever the lane resizes. Subscribing starts watching the lane; disposing the subscription stops it.
    /// </summary>
    internal IObservable<Unit> Resizes(ElementReference lane)
        => _resizes.Watch("observe", lane);
}
