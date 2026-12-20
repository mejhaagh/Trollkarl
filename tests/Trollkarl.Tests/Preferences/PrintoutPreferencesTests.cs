using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using System.Reactive.Linq;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Preferences;

namespace Trollkarl.Tests.Preferences;

internal sealed class PrintoutPreferencesTests
{
    private const string Key = "trollkarl/printout-options";
    private const string EmptyFieldsIncluded = """{"IncludesEmptyFields":true,"HasColoredBackgrounds":false}""";

    [Test]
    public async Task RestoringWithoutStoredOptionsGivesDefaults()
    {
        using Fixture fixture = new();

        await fixture.Preferences.Restore();

        Assert.That(fixture.Options, Is.EqualTo(PrintoutOptions.Default));
    }

    [Test]
    public async Task RestoringGivesStoredOptions()
    {
        using Fixture fixture = new();
        fixture.Keep(EmptyFieldsIncluded);

        await fixture.Preferences.Restore();

        Assert.That(fixture.Options, Is.EqualTo(new PrintoutOptions(true, false)));
    }

    [Test]
    public async Task RestoringUnreadableOptionsGivesDefaults()
    {
        using Fixture fixture = new();
        fixture.Keep("not options");

        await fixture.Preferences.Restore();

        Assert.That(fixture.Options, Is.EqualTo(PrintoutOptions.Default));
    }

    [Test]
    public async Task RestoringFromFailingStorageGivesDefaults()
    {
        using Fixture fixture = new();
        fixture.FailReading();

        await fixture.Preferences.Restore();

        Assert.That(fixture.Options, Is.EqualTo(PrintoutOptions.Default));
    }

    [Test]
    public async Task ChangingGivesNewOptions()
    {
        using Fixture fixture = new();

        await fixture.Preferences.Change(new PrintoutOptions(true, false));

        Assert.That(fixture.Options, Is.EqualTo(new PrintoutOptions(true, false)));
    }

    [Test]
    public async Task ChangingStoresOptions()
    {
        using Fixture fixture = new();

        await fixture.Preferences.Change(new PrintoutOptions(true, false));

        Assert.That(fixture.Written, Is.EqualTo([EmptyFieldsIncluded]));
    }

    [Test]
    public async Task ChangingWithFailingStorageStillGivesNewOptions()
    {
        using Fixture fixture = new();
        fixture.FailWriting();

        await fixture.Preferences.Change(new PrintoutOptions(true, false));

        Assert.That(fixture.Options, Is.EqualTo(new PrintoutOptions(true, false)));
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
            _context.Services.AddSingleton<PrintoutPreferences>();
            Preferences = _context.Services.GetRequiredService<PrintoutPreferences>();
        }

        public PrintoutPreferences Preferences { get; }

        public PrintoutOptions Options => Preferences.Options.FirstAsync().Wait();

        public IReadOnlyList<object?> Written
            =>
            [
                .. _localStorage.Invocations["write"]
                    .Where(write => Equals(write.Arguments[0], Key))
                    .Select(write => write.Arguments[1])
            ];

        public void Keep(string text)
            => _localStorage.Setup<string?>("read", Key).SetResult(text);

        public void FailReading()
            => _localStorage.Setup<string?>("read", Key).SetException(new JSException("Storage is blocked."));

        public void FailWriting()
            => _localStorage.SetupVoid("write", _ => true).SetException(new JSException("Storage is blocked."));

        public void Dispose()
            => _context.Dispose();
    }
}
