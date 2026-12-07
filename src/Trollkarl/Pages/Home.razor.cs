using JetBrains.Annotations;
using Trollkarl.Model;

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

    private void SetCluesAndSecrets(CluesAndSecrets cluesAndSecrets)
        => _document = _document with
        {
            CluesAndSecrets = cluesAndSecrets
        };
}
