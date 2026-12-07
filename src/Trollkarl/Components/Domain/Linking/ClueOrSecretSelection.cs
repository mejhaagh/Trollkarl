using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Linking;

internal abstract record ClueOrSecretSelection;

internal sealed record NoSelection : ClueOrSecretSelection;

internal sealed record ClueSelection(Id<Clue> ClueId) : ClueOrSecretSelection;

internal sealed record SecretSelection(Id<Secret> SecretId) : ClueOrSecretSelection;

internal static class ClueOrSecretSelectionExtensions
{
    extension(ClueOrSecretSelection selection)
    {
        public bool Selects(Id<Clue> clueId)
            => selection == new ClueSelection(clueId);

        public bool Selects(Id<Secret> secretId)
            => selection == new SecretSelection(secretId);

        public ClueOrSecretSelection Toggle(Id<Clue> clueId)
            => selection.Selects(clueId)
                ? new NoSelection()
                : new ClueSelection(clueId);

        public ClueOrSecretSelection Toggle(Id<Secret> secretId)
            => selection.Selects(secretId)
                ? new NoSelection()
                : new SecretSelection(secretId);
    }

    extension(Link link)
    {
        public bool Contains(ClueOrSecretSelection selection)
            => selection.Selects(link.ClueId) || selection.Selects(link.SecretId);
    }
}
