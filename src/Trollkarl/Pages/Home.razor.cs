using JetBrains.Annotations;
using Microsoft.AspNetCore.Components.Forms;
using Trollkarl.Model;
using Trollkarl.Model.Storage;

namespace Trollkarl.Pages;

[UsedImplicitly]
public partial class Home(IDocumentSerializer serializer)
{
    private Document _document = Document.Empty;
    private string? _lastFileName;

    private string TabTitle
        => string.IsNullOrWhiteSpace(_document.Mystery.Title)
            ? "Unnamed mystery"
            : _document.Mystery.Title;

    private string FileName => _lastFileName ?? TabTitle;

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

    private async Task Load(IBrowserFile file)
    {
        await using var source = file.OpenReadStream();
        switch (await serializer.Load(source))
        {
            case Loaded loaded:
                _document = loaded.Document;
                _lastFileName = file.Name;
                break;
            case Failed:
                break;
        }
    }

    private Task Write(Stream target)
        => serializer.Save(_document, target);

    private void RememberFileName(string fileName)
        => _lastFileName = fileName;
}
