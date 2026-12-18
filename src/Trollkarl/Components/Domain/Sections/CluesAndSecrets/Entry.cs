using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Sections.CluesAndSecrets;

/// <summary>
/// A clue or secret in its column, with the label it is shown under and the anchor its arrows start or end at.
/// </summary>
public sealed record Entry<T>(Id<T> Id, T Value, string Label, AnchorId AnchorId)
    where T : IClueOrSecret;
