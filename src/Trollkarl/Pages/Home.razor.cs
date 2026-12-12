using JetBrains.Annotations;
using Microsoft.AspNetCore.Components.Forms;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model;
using Trollkarl.Model.Storage;

namespace Trollkarl.Pages;

[UsedImplicitly]
public partial class Home(IDocumentSerializer serializer, Downloads downloads)
{
    private Document _document = Document.Empty;
    private SavingOverlay _savingOverlay = null!;
    private string? _lastFileName;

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

    private Task OpenSaving()
        => _savingOverlay.Open(_lastFileName ?? TabTitle);

    private async Task Save(string fileName)
    {
        _lastFileName = fileName;
        using var file = new MemoryStream();
        await serializer.Save(_document, file);
        file.Position = 0;
        await downloads.Download(fileName, file);
    }
}
