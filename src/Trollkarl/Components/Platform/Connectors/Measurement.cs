using System.Collections.Immutable;
using System.Globalization;

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// Positions of anchor centres relative to the top left corner of a <see cref="ConnectorLane"/>, as measured in the browser.
/// </summary>
internal sealed record Measurement(double Width, ImmutableDictionary<AnchorId, Point> Anchors)
{
    public static Measurement Empty { get; } = new(0, []);

    public bool Equals(Measurement? other)
        => other is not null
            && Math.Abs(Width - other.Width) < 0.01
            && Anchors.Count == other.Anchors.Count
            && Anchors.All(anchor => other.Anchors.TryGetValue(anchor.Key, out var point) && point == anchor.Value);

    public override int GetHashCode()
        => HashCode.Combine(Width, Anchors.Count);
}

internal static class MeasurementExtensions
{
    extension(Measurement measurement)
    {
        public bool Connects(Connection connection)
            => measurement.Anchors.ContainsKey(connection.From) && measurement.Anchors.ContainsKey(connection.To);

        public string Curve(Connection connection)
        {
            var start = measurement.OnLaneEdge(measurement.Anchors[connection.From]);
            var end = measurement.OnLaneEdge(measurement.Anchors[connection.To]);
            double middle = measurement.Width / 2;
            return string.Create(
                CultureInfo.InvariantCulture,
                $"M {start.X} {start.Y} C {middle} {start.Y}, {middle} {end.Y}, {end.X} {end.Y}");
        }

        private Point OnLaneEdge(Point anchor)
            => anchor with
            {
                X = Math.Clamp(anchor.X, 0, measurement.Width)
            };
    }
}
