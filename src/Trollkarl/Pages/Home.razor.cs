using JetBrains.Annotations;
using Trollkarl.Models;

namespace Trollkarl.Pages;

[UsedImplicitly]
public partial class Home
{
    private Document _document = Document.Empty;

    private string TabTitle
        => string.IsNullOrWhiteSpace(_document.Mystery.Title)
            ? "Unnamed mystery"
            : _document.Mystery.Title;

    private void SetMystery(Mystery mystery)
        => _document = _document with
        {
            Mystery = mystery
        };

    private void SetSecretsAndClues(SecretsAndClues secretsAndClues)
        => _document = _document with
        {
            SecretsAndClues = secretsAndClues
        };
}
