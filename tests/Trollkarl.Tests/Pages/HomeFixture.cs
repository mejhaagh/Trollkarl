using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Pages;
using DomainComponents = Trollkarl.Components.Domain;

namespace Trollkarl.Tests.Pages;

internal sealed class HomeFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _downloads;
    private readonly IRenderedComponent<Home> _home;

    public HomeFixture()
    {
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _downloads = _context.JSInterop.SetupModule("./js/downloads.js");
        _context.Services.AddSingleton<JsModuleFactory>();
        _context.Services.AddSingleton<Overlays>();
        _context.Services.AddSingleton<Downloads>();
        _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
        _context.ComponentFactories.AddStub<DomainComponents.CluesAndSecrets>();
        _home = _context.Render<Home>();
    }

    public StubDocumentSerializer Serializer { get; } = new();

    public string? OfferedFileName => _home.Find("#file-name").GetAttribute("value");

    public string? DownloadedFileName => (string?)_downloads.Invocations["download"].Single().Arguments[0];

    public string? Title => _home.Find("#title").GetAttribute("value");

    public void LoadFile(string fileName)
        => _home.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", fileName));

    public void TypeTitle(string title)
        => _home.Find("#title").Input(title);

    public void TypeFileName(string fileName)
        => _home.Find("#file-name").Input(fileName);

    public void ClickSave()
        => _home.Find("nav.toolbar button").Click();

    public void ConfirmSaving()
        => _home.Find("dialog form").Submit();

    public void Dispose()
        => _context.Dispose();
}
