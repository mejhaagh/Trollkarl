using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Linking;

internal abstract record SecretOrClueSelection;

internal sealed record NoSelection : SecretOrClueSelection;

internal sealed record SecretSelection(Id<Secret> SecretId) : SecretOrClueSelection;

internal sealed record ClueSelection(Id<Clue> ClueId) : SecretOrClueSelection;

internal static class SecretOrClueSelectionExtensions
{
    extension(SecretOrClueSelection selection)
    {
        public bool Selects(Id<Secret> secretId)
            => selection == new SecretSelection(secretId);

        public bool Selects(Id<Clue> clueId)
            => selection == new ClueSelection(clueId);

        public SecretOrClueSelection Toggle(Id<Secret> secretId)
            => selection.Selects(secretId)
                ? new NoSelection()
                : new SecretSelection(secretId);

        public SecretOrClueSelection Toggle(Id<Clue> clueId)
            => selection.Selects(clueId)
                ? new NoSelection()
                : new ClueSelection(clueId);
    }

    extension(Link link)
    {
        public bool Contains(SecretOrClueSelection selection)
            => selection.Selects(link.SecretId) || selection.Selects(link.ClueId);
    }
}
