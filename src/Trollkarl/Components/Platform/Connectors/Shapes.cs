using System.Globalization;

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// SVG path data for drawing a connection within a measured lane.
/// </summary>
internal static class Shapes
{
    private const double ArrowheadLength = 8;
    private const double ArrowheadHalfWidth = 4;

    public static string Curve(Measurement measurement, Connection connection)
    {
        var start = Start(measurement, connection);
        var end = End(measurement, connection);
        var middle = measurement.Width / 2;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"M {start.X} {start.Y} C {middle} {start.Y}, {middle} {end.Y}, {end.X} {end.Y}");
    }

    /// <summary>
    /// A triangle with its tip on the end of the curve. The curve enters its end horizontally, so the triangle
    /// points straight towards the side it ends on.
    /// </summary>
    public static string Arrowhead(Measurement measurement, Connection connection)
    {
        var start = Start(measurement, connection);
        var end = End(measurement, connection);
        var baseX = end.X > start.X
            ? end.X - ArrowheadLength
            : end.X + ArrowheadLength;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"M {end.X} {end.Y} L {baseX} {end.Y - ArrowheadHalfWidth} L {baseX} {end.Y + ArrowheadHalfWidth} Z");
    }

    private static Point Start(Measurement measurement, Connection connection)
        => OnLaneEdge(measurement, measurement.Anchors[connection.From]);

    private static Point End(Measurement measurement, Connection connection)
        => OnLaneEdge(measurement, measurement.Anchors[connection.To]);

    private static Point OnLaneEdge(Measurement measurement, Point anchor)
        => anchor with
        {
            X = Math.Clamp(anchor.X, 0, measurement.Width)
        };
}
