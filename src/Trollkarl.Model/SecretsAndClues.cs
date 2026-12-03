using System.Collections.Immutable;

namespace Trollkarl.Model;

public sealed record SecretsAndClues(ImmutableList<Secret> Secrets, ImmutableList<Clue> Clues, ImmutableHashSet<Link> Links)
{
    public static SecretsAndClues Empty { get; } = new(
        [.. Enumerable.Repeat(Secret.Empty, 10)],
        [.. Enumerable.Repeat(Clue.Empty, 10)],
        []);
}

public static class SecretsAndCluesExtensions
{
    extension(SecretsAndClues secretsAndClues)
    {
        public bool IsLinked(int secretIndex, int clueIndex)
            => secretsAndClues.Links.Contains(new Link(secretIndex, clueIndex));

        public SecretsAndClues AddLink(int secretIndex, int clueIndex)
            => secretsAndClues with
            {
                Links = secretsAndClues.Links.Add(new Link(secretIndex, clueIndex))
            };

        public SecretsAndClues RemoveLink(int secretIndex, int clueIndex)
            => secretsAndClues with
            {
                Links = secretsAndClues.Links.Remove(new Link(secretIndex, clueIndex))
            };
    }
}
