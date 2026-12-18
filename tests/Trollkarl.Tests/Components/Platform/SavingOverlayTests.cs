using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class SavingOverlayTests
{
    [Test]
    public void OpeningShowsOverlay()
    {
        using var fixture = new Fixture();

        fixture.Open("The Drowned Mill");

        Assert.That(fixture.IsShown, Is.True);
    }

    [Test]
    public void OpeningFillsInGivenName()
    {
        using var fixture = new Fixture();

        fixture.Open("The Drowned Mill");

        Assert.That(fixture.Name, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void OpeningFillsInGivenNameWithoutExtension()
    {
        using var fixture = new Fixture();

        fixture.Open("mill-draft.vson");

        Assert.That(fixture.Name, Is.EqualTo("mill-draft"));
    }

    [Test]
    public void SavingReportsNameWithExtension()
    {
        using var fixture = new Fixture();
        fixture.Open("The Drowned Mill");

        fixture.Save();

        Assert.That(fixture.SavedName, Is.EqualTo("The Drowned Mill.vson"));
    }

    [Test]
    public void SavingReportsTypedName()
    {
        using var fixture = new Fixture();
        fixture.Open("The Drowned Mill");
        fixture.Type("mill-draft");

        fixture.Save();

        Assert.That(fixture.SavedName, Is.EqualTo("mill-draft.vson"));
    }

    [Test]
    public void SavingNameThatEndsInExtensionKeepsSingleExtension()
    {
        using var fixture = new Fixture();
        fixture.Open("mill.VSON");

        fixture.Save();

        Assert.That(fixture.SavedName, Is.EqualTo("mill.vson"));
    }

    [Test]
    public void SavingClosesOverlay()
    {
        using var fixture = new Fixture();
        fixture.Open("The Drowned Mill");

        fixture.Save();

        Assert.That(fixture.IsClosed, Is.True);
    }

    [Test]
    public void CancellingClosesOverlayWithoutSaving()
    {
        using var fixture = new Fixture();
        fixture.Open("The Drowned Mill");

        fixture.Cancel();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fixture.IsClosed, Is.True, "closed");
            Assert.That(fixture.SavedName, Is.Null, "saved name");
        }
    }

    [Test]
    public void BlankNameCannotBeSaved()
    {
        using var fixture = new Fixture();
        fixture.Open("The Drowned Mill");

        fixture.Type("  ");

        Assert.That(fixture.IsSaveDisabled, Is.True);
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly BunitJSModuleInterop _overlays;
        private readonly IRenderedComponent<SavingOverlay> _overlay;

        public Fixture()
        {
            _overlays = _context.JSInterop.SetupModule("./js/overlays.js");
            _overlays.SetupVoid("show", _ => true).SetVoidResult();
            _overlays.SetupVoid("close", _ => true).SetVoidResult();
            _context.Services.AddPlatformServices();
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
}
