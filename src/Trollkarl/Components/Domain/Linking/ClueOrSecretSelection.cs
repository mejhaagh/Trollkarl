using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Linking;

internal readonly union ClueOrSecretSelection(NoSelection, ClueSelection, SecretSelection);
internal sealed record NoSelection;
internal sealed record ClueSelection(Id<Clue> ClueId);
internal sealed record SecretSelection(Id<Secret> SecretId);

internal static class ClueOrSecretSelectionExtensions
{
    extension(ClueOrSecretSelection selection)
    {
        public bool Selects(Id<Clue> clueId)
            => selection is ClueSelection { ClueId: var selected }
            && selected == clueId;

        public bool Selects(Id<Secret> secretId)
            => selection is SecretSelection { SecretId: var selected }
            && selected == secretId;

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
