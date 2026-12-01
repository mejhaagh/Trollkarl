using System.Collections.Immutable;

namespace Trollkarl.Models;

internal sealed record Mystery(string Title, string Description, ImmutableList<Secret> Secrets, ImmutableList<Clue> Clues)
{
    public static Mystery Empty { get; } = new(
        string.Empty,
        string.Empty,
        [.. Enumerable.Repeat(Secret.Empty, 10)],
        [.. Enumerable.Repeat(Clue.Empty, 10)]);
}
