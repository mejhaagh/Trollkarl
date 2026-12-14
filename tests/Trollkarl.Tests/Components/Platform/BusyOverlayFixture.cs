using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class BusyOverlayFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _overlays;

    public BusyOverlayFixture()
    {
        _overlays = _context.JSInterop.SetupModule("./js/overlays.js");
        _overlays.SetupVoid("show", _ => true).SetVoidResult();
        _overlays.SetupVoid("close", _ => true).SetVoidResult();
        _context.Services.AddPlatformServices();
        _context.Render<BusyOverlay>();
    }

    public bool IsShown => _overlays.Invocations["show"].Count > 0;

    public bool IsClosed => _overlays.Invocations["close"].Count > 0;

    public Task Run(Func<Task> work)
        => _context.Services.GetRequiredService<Busy>().Run(work);

    public void Dispose()
        => _context.Dispose();
}
