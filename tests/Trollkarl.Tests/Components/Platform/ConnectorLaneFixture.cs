using AngleSharp.Dom;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class ConnectorLaneFixture : IAsyncDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _anchorPositions;
    private readonly BunitJSModuleInterop _resizes;
    private readonly JSRuntimeInvocationHandler<Measurement> _measure;
    private readonly BunitJSModuleInterop _observer;
    private readonly IRenderedComponent<ConnectorLane> _lane;

    public ConnectorLaneFixture(Measurement measurement, params Connection[] connections)
    {
        _anchorPositions = _context.JSInterop.SetupModule("./js/anchor-positions.js");
        _resizes = _context.JSInterop.SetupModule("./js/resizes.js");
        _measure = _anchorPositions.Setup<Measurement>("measure", _ => true);
        _observer = _resizes.SetupModule("observe", _ => true);
        _measure.SetResult(measurement);
        _observer.SetupVoid("disconnect");
        _context.Services.AddSingleton<JsModuleFactory>();
        _context.Services.AddSingleton<Tracker>();
        _lane = _context.Render<ConnectorLane>(parameters => parameters
            .Add(lane => lane.Connections, connections));
    }

    public IReadOnlyList<IElement> Arrows => _lane.FindAll("svg.connector-lane > g");

    public IReadOnlyList<IElement> Lines => _lane.FindAll("svg.connector-lane > g > path.line");

    public IReadOnlyList<IElement> Arrowheads => _lane.FindAll("svg.connector-lane > g > path.arrowhead");

    public bool IsObserverDisconnected => _observer.Invocations["disconnect"].Count > 0;

    public Task Resize(Measurement measurement)
    {
        _measure.SetResult(measurement);
        return _lane.InvokeAsync(CallBrowserCallback);
    }

    public Task RemoveLane()
        => _context.DisposeComponentsAsync();

    public ValueTask DisposeAsync()
        => _context.DisposeAsync();

    /// <summary>
    /// Calls the resize callback by name on the object passed to <c>observe</c>, as the browser does.
    /// </summary>
    private void CallBrowserCallback()
    {
        var reference = _resizes.Invocations["observe"].Single().Arguments[1]!;
        var listener = reference.GetType().GetProperty("Value")!.GetValue(reference)!;
        listener.GetType().GetMethod("OnResize")!.Invoke(listener, []);
    }
}
