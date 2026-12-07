using System.Globalization;

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// SVG path data for drawing a connection within a measured lane.
/// </summary>
internal static class Shapes
{
    private const double ArrowheadLength = 8;
    private const double ArrowheadHalfWidth = 4;

    /// <summary>
    /// A curve from the start to the base of the arrowhead. A curve is only exactly horizontal at its end point,
    /// so ending at the base, not the tip, makes it meet the arrowhead in the middle of its base however steep it is.
    /// </summary>
    public static string Curve(Measurement measurement, Connection connection)
    {
        var start = Start(measurement, connection);
        var end = ArrowheadBase(measurement, connection);
        var middle = measurement.Width / 2;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"M {start.X} {start.Y} C {middle} {start.Y}, {middle} {end.Y}, {end.X} {end.Y}");
    }

    /// <summary>
    /// A triangle with its tip on the end anchor's lane edge, pointing straight towards the side it ends on.
    /// </summary>
    public static string Arrowhead(Measurement measurement, Connection connection)
    {
        var tip = End(measurement, connection);
        var bottom = ArrowheadBase(measurement, connection);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"M {tip.X} {tip.Y} L {bottom.X} {bottom.Y - ArrowheadHalfWidth} L {bottom.X} {bottom.Y + ArrowheadHalfWidth} Z");
    }

    private static Point Start(Measurement measurement, Connection connection)
        => OnLaneEdge(measurement, measurement.Anchors[connection.From]);

    private static Point ArrowheadBase(Measurement measurement, Connection connection)
    {
        var start = Start(measurement, connection);
        var end = End(measurement, connection);
        return end with
        {
            X = end.X > start.X
                ? end.X - ArrowheadLength
                : end.X + ArrowheadLength
        };
    }

    private static Point End(Measurement measurement, Connection connection)
        => OnLaneEdge(measurement, measurement.Anchors[connection.To]);

    private static Point OnLaneEdge(Measurement measurement, Point anchor)
        => anchor with
        {
            X = Math.Clamp(anchor.X, 0, measurement.Width)
        };
}
