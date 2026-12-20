using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Preferences;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class SavePrintoutOptionsTests
{
    private const string Key = "trollkarl/printout-options";
    private const string EmptyFieldsIncluded = """{"IncludesEmptyFields":true,"HasColoredBackgrounds":false}""";

    [Test]
    public async Task RestoringWithoutAutosaveGivesDefaults()
    {
        using Fixture fixture = new();

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<PrintoutOptions>)new Restored<PrintoutOptions>(PrintoutOptions.Default)));
    }

    [Test]
    public async Task RestoringGivesAutosavedOptions()
    {
        using Fixture fixture = new();
        fixture.Keep(EmptyFieldsIncluded);

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<PrintoutOptions>)new Restored<PrintoutOptions>(new PrintoutOptions(true, false))));
    }

    [Test]
    public async Task RestoringUnreadableAutosaveFails()
    {
        using Fixture fixture = new();
        fixture.Keep("not options");

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<PrintoutOptions>)new RestoreFailed()));
    }

    [Test]
    public async Task StoringWritesOptions()
    {
        using Fixture fixture = new();

        await fixture.Autosave.Store(new PrintoutOptions(true, false));

        Assert.That(fixture.Written, Is.EqualTo([EmptyFieldsIncluded]));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly BunitJSModuleInterop _localStorage;

        public Fixture()
        {
            _context.JSInterop.Mode = JSRuntimeMode.Loose;
            _localStorage = _context.JSInterop.SetupModule("./js/local-storage.js");
            _context.Services.AddPlatformServices();
            _context.Services.AddSingleton<SavePrintoutOptions>();
            Autosave = _context.Services.GetRequiredService<SavePrintoutOptions>();
        }

        public SavePrintoutOptions Autosave { get; }

        public IReadOnlyList<object?> Written
            =>
            [
                .. _localStorage.Invocations["write"]
                    .Where(write => Equals(write.Arguments[0], Key))
                    .Select(write => write.Arguments[1])
            ];

        public void Keep(string text)
            => _localStorage.Setup<string?>("read", Key).SetResult(text);

        public void Dispose()
            => _context.Dispose();
    }
}
