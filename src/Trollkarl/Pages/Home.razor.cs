using JetBrains.Annotations;
using Trollkarl.Models;

namespace Trollkarl.Pages;

[UsedImplicitly]
public partial class Home
{
    private Mystery _mystery = Mystery.Empty;

    private string TabTitle
        => string.IsNullOrWhiteSpace(_mystery.Title)
            ? "Unnamed mystery"
            : _mystery.Title;

    private static string SecretLabel(int index)
        => $"Secret {index + 1}";

    private static string ClueLabel(int index)
        => $"Clue {index + 1}";

    private void SetTitle(string title)
        => _mystery = _mystery with
        {
            Title = title
        };

    private void SetDescription(string description)
        => _mystery = _mystery with
        {
            Description = description
        };

    private void SetSecretText(int index, string text)
        => UpdateSecret(index, secret => secret with
        {
            Text = text
        });

    private void SetSecretCentral(int index, bool isCentral)
        => UpdateSecret(index, secret => secret with
        {
            IsCentral = isCentral
        });

    private void UpdateSecret(int index, Func<Secret, Secret> update)
        => _mystery = _mystery with
        {
            Secrets = _mystery.Secrets.SetItem(index, update(_mystery.Secrets[index]))
        };

    private void SetClueText(int index, string text)
        => UpdateClue(index, clue => clue with
        {
            Text = text
        });

    private void SetClueCentral(int index, bool isCentral)
        => UpdateClue(index, clue => clue with
        {
            IsCentral = isCentral
        });

    private void UpdateClue(int index, Func<Clue, Clue> update)
        => _mystery = _mystery with
        {
            Clues = _mystery.Clues.SetItem(index, update(_mystery.Clues[index]))
        };
}
