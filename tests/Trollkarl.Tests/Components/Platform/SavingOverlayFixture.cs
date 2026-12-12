using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class SavingOverlayFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _overlays;
    private readonly IRenderedComponent<SavingOverlay> _overlay;

    public SavingOverlayFixture()
    {
        _overlays = _context.JSInterop.SetupModule("./js/overlays.js");
        _overlays.Setup<object?>("show", _ => true).SetResult(null);
        _overlays.Setup<object?>("close", _ => true).SetResult(null);
        _context.Services.AddSingleton<JsModuleFactory>();
        _context.Services.AddSingleton<Overlays>();
        _overlay = _context.Render<SavingOverlay>(parameters => parameters
            .Add(overlay => overlay.Title, "Save mystery")
            .Add(overlay => overlay.Extension, ".vson")
            .Add(overlay => overlay.OnSave, name => SavedName = name));
    }

    public string? SavedName { get; private set; }

    public bool IsShown => _overlays.Invocations["show"].Count > 0;

    public bool IsClosed => _overlays.Invocations["close"].Count > 0;

    public string? Name => _overlay.Find("input").GetAttribute("value");

    public bool IsSaveDisabled => _overlay.Find("button[type='submit']").HasAttribute("disabled");

    public void Open(string name)
        => _overlay.InvokeAsync(() => _overlay.Instance.Open(name)).Wait();

    public void Type(string name)
        => _overlay.Find("input").Input(name);

    public void Save()
        => _overlay.Find("form").Submit();

    public void Cancel()
        => _overlay.Find("button[type='button']").Click();

    public void Dispose()
        => _context.Dispose();
}
