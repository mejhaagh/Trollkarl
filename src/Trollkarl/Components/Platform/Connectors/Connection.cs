using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// An arrow from the element with id <paramref name="From"/> to the element with id <paramref name="To"/>,
/// drawn with the given CSS class.
/// </summary>
public sealed record Connection(AnchorId From, AnchorId To, CssClass CssClass);
