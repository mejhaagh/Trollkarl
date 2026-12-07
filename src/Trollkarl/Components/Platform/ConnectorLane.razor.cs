using Microsoft.AspNetCore.Components;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using Trollkarl.Components.Platform.Connectors;

namespace Trollkarl.Components.Platform;

/// <summary>
/// Draws curved arrows between elements on either side of the lane. The elements are found by id and measured
/// again after every render and whenever the lane resizes.
/// </summary>
public sealed partial class ConnectorLane(Tracker tracker) : IDisposable
{
    private readonly string _arrowId = $"connector-arrow-{Guid.NewGuid():N}";
    private readonly Subject<Unit> _rendered = new();
    private ElementReference _lane;
    private Measurement _measurement = Measurement.Empty;
    private IDisposable _redraws = Disposable.Empty;

    [Parameter, EditorRequired]
    public IReadOnlyList<Connection> Connections { get; set; } = [];

    private IEnumerable<Connection> DrawnConnections => Connections.Where(_measurement.Connects);

    private string ArrowReference => $"url(#{_arrowId})";

    private IEnumerable<AnchorId> AnchorIds => Connections
        .SelectMany(connection => new[] { connection.From, connection.To })
        .Distinct();

    public void Dispose()
    {
        _redraws.Dispose();
        _rendered.Dispose();
    }

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
            _redraws = _rendered
                .Merge(tracker.Resizes(_lane))
                .Select(_ => tracker.Measure(_lane, AnchorIds))
                .Switch()
                .DistinctUntilChanged()
                .Subscribe(Redraw);

        _rendered.OnNext(Unit.Default);
    }

    private string Curve(Connection connection)
        => _measurement.Curve(connection);

    private void Redraw(Measurement measurement)
    {
        _measurement = measurement;
        StateHasChanged();
    }
}
