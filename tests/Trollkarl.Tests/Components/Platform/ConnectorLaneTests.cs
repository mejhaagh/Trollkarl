using System.Collections.Immutable;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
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
        await using ConnectorLaneFixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        var line = fixture.Lines.Single();

        Assert.That(line.GetAttribute("d"), Is.EqualTo("M 100 30 C 50 30, 50 10, 8 10"));
    }

    [Test]
    public async Task ConnectionIsDrawnWithItsCssClass()
    {
        await using ConnectorLaneFixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        var arrow = fixture.Arrows.Single();

        Assert.That(arrow.ClassList, Does.Contain("faint"));
    }

    [Test]
    public async Task ArrowheadPointsLeftIntoAnchorOnLeftEdge()
    {
        await using ConnectorLaneFixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        var arrowhead = fixture.Arrowheads.Single();

        Assert.That(arrowhead.GetAttribute("d"), Is.EqualTo("M 0 10 L 8 6 L 8 14 Z"));
    }

    [Test]
    public async Task ArrowheadPointsRightIntoAnchorOnRightEdge()
    {
        await using ConnectorLaneFixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), new Connection(Secret, Clue, CssClass.Faint));

        var arrowhead = fixture.Arrowheads.Single();

        Assert.That(arrowhead.GetAttribute("d"), Is.EqualTo("M 100 30 L 92 26 L 92 34 Z"));
    }

    [Test]
    [SetCulture("nl-NL")]
    public async Task FractionalPositionsAreWrittenWithDecimalPoints()
    {
        await using ConnectorLaneFixture fixture = new(Measured(clue: new(150, 30.5), secret: new(-20, 10)), ClueToSecret);

        var line = fixture.Lines.Single();

        Assert.That(line.GetAttribute("d"), Is.EqualTo("M 100 30.5 C 50 30.5, 50 10, 8 10"));
    }

    [Test]
    public async Task ResizingRedrawsConnectionAtNewPositions()
    {
        await using ConnectorLaneFixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        await fixture.Resize(Measured(clue: new(150, 80), secret: new(-20, 40)));

        Assert.That(fixture.Lines.Single().GetAttribute("d"), Is.EqualTo("M 100 80 C 50 80, 50 40, 8 40"));
    }

    [Test]
    public async Task RemovingLaneStopsObservingResizes()
    {
        await using ConnectorLaneFixture fixture = new(Measured(clue: new(150, 30), secret: new(-20, 10)), ClueToSecret);

        await fixture.RemoveLane();

        Assert.That(fixture.IsObserverDisconnected, Is.True);
    }

    private static Measurement Measured(Point clue, Point secret)
        => new(100, ImmutableDictionary<AnchorId, Point>.Empty
            .Add(Clue, clue)
            .Add(Secret, secret));
}
