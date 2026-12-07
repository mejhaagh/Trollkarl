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
        public bool IsLinked(Id<Secret> secretId, Id<Clue> clueId)
            => secretsAndClues.Links.Contains(new Link(secretId, clueId));

        public bool IsCentral(Link link)
            => secretsAndClues.Secrets[link.SecretId.Index].IsCentral
                && secretsAndClues.Clues[link.ClueId.Index].IsCentral;

        public SecretsAndClues AddLink(Id<Secret> secretId, Id<Clue> clueId)
            => secretsAndClues with
            {
                Links = secretsAndClues.Links.Add(new Link(secretId, clueId))
            };

        public SecretsAndClues RemoveLink(Id<Secret> secretId, Id<Clue> clueId)
            => secretsAndClues with
            {
                Links = secretsAndClues.Links.Remove(new Link(secretId, clueId))
            };
    }
}
