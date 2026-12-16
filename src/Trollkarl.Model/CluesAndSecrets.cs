using System.Collections.Immutable;
using Trollkarl.Model.Collections;

namespace Trollkarl.Model;

public sealed record CluesAndSecrets(
    ImmutableDictionary<Id<Clue>, Clue> Clues,
    ImmutableDictionary<Id<Secret>, Secret> Secrets,
    ImmutableHashSet<Link> Links)
{
    public static CluesAndSecrets Empty { get; } = new(EmptyEntries<Clue>(), EmptyEntries<Secret>(), []);

    public bool Equals(CluesAndSecrets? other)
        => other is not null
            && Clues.HasEqualEntries(other.Clues)
            && Secrets.HasEqualEntries(other.Secrets)
            && Links.SetEquals(other.Links);

    public override int GetHashCode()
        => HashCode.Combine(Clues.UnorderedHashCode(), Secrets.UnorderedHashCode(), Links.UnorderedHashCode());

    private static ImmutableDictionary<Id<T>, T> EmptyEntries<T>()
        where T : IFillable<T>
        => Enumerable
            .Range(0, 10)
            .ToImmutableDictionary(number => new Id<T>(number), _ => T.Empty);
}

public static class CluesAndSecretsExtensions
{
    extension(CluesAndSecrets cluesAndSecrets)
    {
        public bool IsLinked(Id<Clue> clueId, Id<Secret> secretId)
            => cluesAndSecrets.Links.Contains(new Link(clueId, secretId));

        public bool IsCentral(Link link)
            => cluesAndSecrets.Clues[link.ClueId].IsCentral
                && cluesAndSecrets.Secrets[link.SecretId].IsCentral;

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
                Links =
                [
                    .. cluesAndSecrets.Links.Where(link
                        => cluesAndSecrets.Clues.ContainsKey(link.ClueId)
                        && cluesAndSecrets.Secrets.ContainsKey(link.SecretId))
                ]
            };
    }
}
