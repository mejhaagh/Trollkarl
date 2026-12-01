using System.Collections.Immutable;

namespace Trollkarl.Models;

public sealed record SecretsAndClues(ImmutableList<Secret> Secrets, ImmutableList<Clue> Clues)
{
    public static SecretsAndClues Empty { get; } = new(
        [.. Enumerable.Repeat(Secret.Empty, 10)],
        [.. Enumerable.Repeat(Clue.Empty, 10)]);
}
