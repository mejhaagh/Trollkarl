using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Domain.Linking;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Sections.CluesAndSecrets;

/// <summary>
/// Clues and secrets side by side, with arrows between the linked ones.
/// </summary>
public sealed partial class Columns
{
    [Parameter, EditorRequired]
    public Model.CluesAndSecrets Value { get; set; } = default!;

    [Parameter, EditorRequired]
    public IReadOnlySet<Link> HighlightedLinks { get; set; } = default!;

    [Parameter, EditorRequired]
    public RenderFragment<Entry<Clue>> ClueTemplate { get; set; } = default!;

    [Parameter, EditorRequired]
    public RenderFragment<Entry<Secret>> SecretTemplate { get; set; } = default!;

    private IEnumerable<Entry<Clue>> ClueEntries => Value.Clues
        .Select((pair, position) => new Entry<Clue>(
            pair.Key,
            pair.Value,
            $"Clue {position + 1}",
            pair.Key.ToAnchorId()));

    private IEnumerable<Entry<Secret>> SecretEntries => Value.Secrets
        .Select((pair, position) => new Entry<Secret>(
            pair.Key,
            pair.Value,
            $"Secret {position + 1}",
            pair.Key.ToAnchorId()));

    private IReadOnlyList<Connection> Connections => Value.Links
        .Select(link => link.Connection(LinkClass(link)))
        .ToList();

    private CssClass LinkClass(Link link)
        => (IsHighlighted: HighlightedLinks.Contains(link), IsCentral: Value.IsCentral(link)) switch
        {
            (IsHighlighted: true, IsCentral: true) => CssClass.Highlighted.With(CssClass.Bold),
            (IsHighlighted: true, IsCentral: false) => CssClass.Highlighted,
            (IsHighlighted: false, IsCentral: true) => CssClass.Bold,
            (IsHighlighted: false, IsCentral: false) => CssClass.Faint
        };
}
