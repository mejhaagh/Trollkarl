using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class ConfirmingButtonFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _overlays;
    private readonly IRenderedComponent<ConfirmingButton> _button;

    public ConfirmingButtonFixture(bool isConfirmationRequired, bool isEnabled = true)
    {
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _overlays = _context.JSInterop.SetupModule("./js/overlays.js");
        _context.Services.AddPlatformServices();
        _button = _context.Render<ConfirmingButton>(parameters => parameters
            .Add(button => button.Label, "New")
            .Add(button => button.IsConfirmationRequired, isConfirmationRequired)
            .Add(button => button.ConfirmationTitle, "New mystery")
            .Add(button => button.ConfirmationMessage, "Unsaved changes will be lost.")
            .Add(button => button.IsEnabled, isEnabled)
            .Add(button => button.OnClick, () => IsClicked = true));
    }

    public bool IsClicked { get; private set; }

    public bool IsEnabled => !_button.Find("button").HasAttribute("disabled");

    public bool IsConfirmationShown => _overlays.Invocations["show"].Count > 0;

    public void Click()
        => _button.Find("button").Click();

    public void Confirm()
        => _button.Find("dialog form").Submit();

    public void Dispose()
        => _context.Dispose();
}
