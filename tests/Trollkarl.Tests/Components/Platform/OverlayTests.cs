using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class OverlayTests
{
    [Test]
    public void ShowingShowsDialog()
    {
        using BunitContext context = new();
        var overlays = SetUpOverlays(context);
        var overlay = RenderOverlay(context);

        overlay.InvokeAsync(() => overlay.Instance.Show()).Wait();

        Assert.That(overlays.Invocations["show"], Has.Count.EqualTo(1));
    }

    [Test]
    public void ClosingClosesDialog()
    {
        using BunitContext context = new();
        var overlays = SetUpOverlays(context);
        var overlay = RenderOverlay(context);

        overlay.InvokeAsync(() => overlay.Instance.Close()).Wait();

        Assert.That(overlays.Invocations["close"], Has.Count.EqualTo(1));
    }

    [Test]
    public void TitleNamesOverlay()
    {
        using BunitContext context = new();
        SetUpOverlays(context);

        var overlay = RenderOverlay(context);

        var titleId = overlay.Find("dialog").GetAttribute("aria-labelledby");
        Assert.That(overlay.Find($"#{titleId}").TextContent, Is.EqualTo("Save mystery"));
    }

    private static BunitJSModuleInterop SetUpOverlays(BunitContext context)
    {
        var overlays = context.JSInterop.SetupModule("./js/overlays.js");
        overlays.Setup<object?>("show", _ => true).SetResult(null);
        overlays.Setup<object?>("close", _ => true).SetResult(null);
        context.Services.AddSingleton<JsModuleFactory>();
        context.Services.AddSingleton<Overlays>();
        return overlays;
    }

    private static IRenderedComponent<Overlay> RenderOverlay(BunitContext context)
        => context.Render<Overlay>(parameters => parameters
            .Add(overlay => overlay.Title, "Save mystery")
            .AddChildContent("<p>Content</p>"));
}
