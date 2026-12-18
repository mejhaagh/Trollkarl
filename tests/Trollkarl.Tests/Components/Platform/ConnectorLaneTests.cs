using AngleSharp.Dom;
using System.Collections.Immutable;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class ConnectorLaneTests
{
    private static readonly AnchorId Clue = new("clue");
    private static readonly AnchorId Secret = new("secret");
    private static readonly Connection ClueToSecret = new(Clue, Secret, CssClass.Faint);

    [Test]
    public async Task ConnectionIsDrawnAsCurveFromLaneEdgeToArrowheadBase()
    {
        await using Fixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        var line = fixture.Lines.Single();

        Assert.That(line.GetAttribute("d"), Is.EqualTo("M 100 30 C 50 30, 50 10, 8 10"));
    }

    [Test]
    public async Task ConnectionIsDrawnWithItsCssClass()
    {
        await using Fixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        var arrow = fixture.Arrows.Single();

        Assert.That(arrow.ClassList, Does.Contain("faint"));
    }

    [Test]
    public async Task ArrowheadPointsLeftIntoAnchorOnLeftEdge()
    {
        await using Fixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        var arrowhead = fixture.Arrowheads.Single();

        Assert.That(arrowhead.GetAttribute("d"), Is.EqualTo("M 0 10 L 8 6 L 8 14 Z"));
    }

    [Test]
    public async Task ArrowheadPointsRightIntoAnchorOnRightEdge()
    {
        await using Fixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), new Connection(Secret, Clue, CssClass.Faint));

        var arrowhead = fixture.Arrowheads.Single();

        Assert.That(arrowhead.GetAttribute("d"), Is.EqualTo("M 100 30 L 92 26 L 92 34 Z"));
    }

    [Test]
    [SetCulture("nl-NL")]
    public async Task FractionalPositionsAreWrittenWithDecimalPoints()
    {
        await using Fixture fixture = new(Measured(clue: new(150, 30.5), secret: new(-20, 10)), ClueToSecret);

        var line = fixture.Lines.Single();

        Assert.That(line.GetAttribute("d"), Is.EqualTo("M 100 30.5 C 50 30.5, 50 10, 8 10"));
    }

    [Test]
    public async Task ResizingRedrawsConnectionAtNewPositions()
    {
        await using Fixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        await fixture.Resize(Measured(clue: new(150, 80), secret: new(-20, 40)));

        Assert.That(fixture.Lines.Single().GetAttribute("d"), Is.EqualTo("M 100 80 C 50 80, 50 40, 8 40"));
    }

    [Test]
    public async Task RemovingLaneStopsObservingResizes()
    {
        await using Fixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        await fixture.RemoveLane();

        Assert.That(fixture.IsObserverDisconnected, Is.True);
    }

    private static Measurement Measured(Point clue, Point secret)
        => new(100, ImmutableDictionary<AnchorId, Point>.Empty
            .Add(Clue, clue)
            .Add(Secret, secret));

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly BunitContext _context = new();
        private readonly BunitJSModuleInterop _anchorPositions;
        private readonly BunitJSModuleInterop _resizes;
        private readonly JSRuntimeInvocationHandler<Measurement> _measure;
        private readonly BunitJSModuleInterop _observer;
        private readonly IRenderedComponent<ConnectorLane> _lane;

        public Fixture(Measurement measurement, params Connection[] connections)
        {
            _anchorPositions = _context.JSInterop.SetupModule("./js/anchor-positions.js");
            _resizes = _context.JSInterop.SetupModule("./js/resizes.js");
            _measure = _anchorPositions.Setup<Measurement>("measure", _ => true);
            _observer = _resizes.SetupModule("observe", _ => true);
            _measure.SetResult(measurement);
            _observer.SetupVoid("disconnect");
            _context.Services.AddPlatformServices();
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
            listener.GetType().GetMethod("Notify")!.Invoke(listener, []);
        }
    }
}
