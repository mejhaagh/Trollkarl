using System.Collections.Immutable;

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// Positions of anchor centres relative to the top left corner of a <see cref="ConnectorLane"/>, as measured in the browser.
/// </summary>
internal sealed record Measurement(double Width, IReadOnlyDictionary<AnchorId, Point> Anchors)
{
    public static Measurement Empty { get; } = new(0, ImmutableDictionary<AnchorId, Point>.Empty);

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
        public bool Contains(Connection connection)
            => measurement.Anchors.ContainsKey(connection.From) && measurement.Anchors.ContainsKey(connection.To);
    }
}
