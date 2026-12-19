using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class PrintButtonTests
{
    [Test]
    public void ClickingOpensPrintDialog()
    {
        using Fixture fixture = new();

        fixture.Click();

        Assert.That(fixture.PrintDialogShown, Is.True);
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly BunitJSModuleInterop _printDialogs;
        private readonly IRenderedComponent<PrintButton> _button;

        public Fixture()
        {
            _printDialogs = _context.JSInterop.SetupModule("./js/print-dialogs.js");
            _printDialogs.SetupVoid("show").SetVoidResult();
            _context.Services.AddPlatformServices();
            _button = _context.Render<PrintButton>(parameters => parameters
                .Add(button => button.Label, "Export"));
        }

        public bool PrintDialogShown => _printDialogs.Invocations["show"].Count == 1;

        public void Click()
            => _button.Find("button").Click();

        public void Dispose()
            => _context.Dispose();
    }
}
