using Microsoft.AspNetCore.Components;
using System.Collections.Immutable;
using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Sections.CluesAndSecrets;

/// <summary>
/// The clues and secrets as they are printed: the filled-in entries and the links between them.
/// </summary>
public sealed partial class Printout
{
    [Parameter, EditorRequired]
    public Model.CluesAndSecrets Value { get; set; } = null!;

    private static IReadOnlySet<Link> HighlightedLinks => ImmutableHashSet<Link>.Empty;
}
