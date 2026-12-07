using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
#pragma warning disable BL0016

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// Measures anchor positions relative to a lane element in the browser, and watches lanes for resizes.
/// </summary>
public sealed class Tracker(IJSRuntime jsRuntime)
{
    private const string ModulePath = "./Components/Platform/ConnectorLane.razor.js";

    private readonly Task<IJSObjectReference> _module = jsRuntime
        .InvokeAsync<IJSObjectReference>("import", ModulePath)
        .AsTask();

    /// <summary>
    /// Emits the measurement once, when subscribed to.
    /// </summary>
    internal IObservable<Measurement> Measure(ElementReference lane, IEnumerable<AnchorId> anchorIds)
        => Observable.FromAsync(async () =>
        {
            var module = await _module;
            return await module.InvokeAsync<Measurement>("measure", lane, anchorIds);
        });

    /// <summary>
    /// Emits whenever the lane resizes. Subscribing starts watching the lane; disposing the subscription stops it.
    /// </summary>
    internal IObservable<Unit> Resizes(ElementReference lane)
        => Observable.Create<Unit>(async observer =>
        {
            var module = await _module;
            var listener = DotNetObjectReference.Create(new Listener(observer));
            var watcher = await module.InvokeAsync<IJSObjectReference>("observe", lane, listener);
            return Disposable.Create(() => _ = Disconnect(watcher));
        });

    private static async Task Disconnect(IJSObjectReference watcher)
    {
        await watcher.InvokeVoidAsync("disconnect");
        await watcher.DisposeAsync();
    }

    /// <summary>
    /// The object the browser calls back on when the lane resizes.
    /// </summary>
    private sealed class Listener(IObserver<Unit> resizes)
    {
        [JSInvokable]
        public void OnResize()
            => resizes.OnNext(Unit.Default);
    }
}
