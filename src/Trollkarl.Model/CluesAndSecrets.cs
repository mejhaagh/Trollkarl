using System.Collections.Immutable;

namespace Trollkarl.Model;

public sealed record CluesAndSecrets(ImmutableList<Clue> Clues, ImmutableList<Secret> Secrets, ImmutableHashSet<Link> Links)
{
    public static CluesAndSecrets Empty { get; } = new(
        [.. Enumerable.Repeat(Clue.Empty, 10)],
        [.. Enumerable.Repeat(Secret.Empty, 10)],
        []);
}

public static class CluesAndSecretsExtensions
{
    extension(CluesAndSecrets cluesAndSecrets)
    {
        public bool IsLinked(Id<Clue> clueId, Id<Secret> secretId)
            => cluesAndSecrets.Links.Contains(new Link(clueId, secretId));

        public bool IsCentral(Link link)
            => cluesAndSecrets.Clues[link.ClueId.Index].IsCentral
                && cluesAndSecrets.Secrets[link.SecretId.Index].IsCentral;

        public CluesAndSecrets AddLink(Id<Clue> clueId, Id<Secret> secretId)
            => cluesAndSecrets with
            {
                Links = cluesAndSecrets.Links.Add(new Link(clueId, secretId))
            };

        public CluesAndSecrets RemoveLink(Id<Clue> clueId, Id<Secret> secretId)
            => cluesAndSecrets with
            {
                Links = cluesAndSecrets.Links.Remove(new Link(clueId, secretId))
            };

        /// <summary>
        /// Keeps only the links whose clue and secret both exist.
        /// </summary>
        public CluesAndSecrets WhereLinksValid()
            => cluesAndSecrets with
            {
                Links = [.. cluesAndSecrets.Links.Where(link
                    => Exists(cluesAndSecrets.Clues, link.ClueId) && Exists(cluesAndSecrets.Secrets, link.SecretId))]
            };
    }

    private static bool Exists<T>(ImmutableList<T> entries, Id<T> id)
        => id.Index >= 0 && id.Index < entries.Count;
}
