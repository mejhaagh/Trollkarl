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

    private void SetSecretsAndClues(SecretsAndClues secretsAndClues)
        => _mystery = _mystery with
        {
            SecretsAndClues = secretsAndClues
        };
}
