using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class ConfirmationOverlayFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _overlays;
    private readonly IRenderedComponent<ConfirmationOverlay> _overlay;

    public ConfirmationOverlayFixture()
    {
        _overlays = _context.JSInterop.SetupModule("./js/overlays.js");
        _overlays.SetupVoid("show", _ => true).SetVoidResult();
        _overlays.SetupVoid("close", _ => true).SetVoidResult();
        _context.Services.AddPlatformServices();
        _overlay = _context.Render<ConfirmationOverlay>(parameters => parameters
            .Add(overlay => overlay.Title, "Open file")
            .Add(overlay => overlay.Message, "Unsaved changes will be lost.")
            .Add(overlay => overlay.OnConfirm, () => IsConfirmed = true));
    }

    public bool IsConfirmed { get; private set; }

    public bool IsShown => _overlays.Invocations["show"].Count > 0;

    public bool IsClosed => _overlays.Invocations["close"].Count > 0;

    public string Message => _overlay.Find("p").TextContent;

    public void Open()
        => _overlay.InvokeAsync(() => _overlay.Instance.Open()).Wait();

    public void Confirm()
        => _overlay.Find("form").Submit();

    public void Cancel()
        => _overlay.Find("button[type='button']").Click();

    public void Dispose()
        => _context.Dispose();
}
