using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class SaveFileButtonTests
{
    [Test]
    public void ClickingOffersGivenFileName()
    {
        using var fixture = new Fixture("The Drowned Mill");

        fixture.Click();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void DisabledButtonCannotBeClicked()
    {
        using var fixture = new Fixture("The Drowned Mill", isEnabled: false);

        Assert.That(fixture.IsEnabled, Is.False);
    }

    [Test]
    public void SavingWritesContent()
    {
        using var fixture = new Fixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.IsWritten, Is.True);
    }

    [Test]
    public void SavingRunsAsBusyWork()
    {
        using var fixture = new Fixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.IsBusy, Is.True);
    }

    [Test]
    public void SavingDownloadsUnderChosenName()
    {
        using var fixture = new Fixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.DownloadedFileName, Is.EqualTo("The Drowned Mill.vson"));
    }

    [Test]
    public void SavingReportsSavedFileName()
    {
        using var fixture = new Fixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.SavedFileName, Is.EqualTo("The Drowned Mill.vson"));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly BunitJSModuleInterop _downloads;
        private readonly IRenderedComponent<SaveFileButton> _button;

        public Fixture(string fileName, bool isEnabled = true)
        {
            _context.JSInterop.Mode = JSRuntimeMode.Loose;
            _downloads = _context.JSInterop.SetupModule("./js/downloads.js");
            _context.Services.AddPlatformServices();
            _ = _context.Services.GetRequiredService<Busy>().Runs.Subscribe(_ => IsBusy = true);
            _button = _context.Render<SaveFileButton>(parameters => parameters
                .Add(button => button.Label, "Save")
                .Add(button => button.Title, "Save mystery")
                .Add(button => button.Extension, ".vson")
                .Add(button => button.FileName, fileName)
                .Add(button => button.Write, Write)
                .Add(button => button.IsEnabled, isEnabled)
                .Add(button => button.OnSaved, name => SavedFileName = name));
        }

        public bool IsWritten { get; private set; }

        public bool IsBusy { get; private set; }

        public string? SavedFileName { get; private set; }

        public bool IsEnabled => !_button.Find("button").HasAttribute("disabled");

        public string? OfferedFileName => _button.Find("#file-name").GetAttribute("value");

        public string? DownloadedFileName => (string?)_downloads.Invocations["download"].Single().Arguments[0];

        public void Click()
            => _button.Find("button").Click();

        public void ConfirmSaving()
            => _button.Find("dialog form").Submit();

        public void Dispose()
            => _context.Dispose();

        private Task Write(Stream target)
        {
            IsWritten = true;
            return Task.CompletedTask;
        }
    }
}
