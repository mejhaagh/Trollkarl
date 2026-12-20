using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class SaveWorkingCopyTests
{
    private const string DocumentKey = "trollkarl/document";
    private const string FileNameKey = "trollkarl/file-name";
    private const string UnsavedChangesKey = "trollkarl/unsaved-changes-flag";

    [Test]
    public async Task RestoringUnreadableAutosaveFails()
    {
        using var fixture = new Fixture();
        fixture.Serializer.LoadResult = new Failed("The file is not a valid mystery.");
        fixture.Keep(DocumentKey, "{}");

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<WorkingCopy>)new RestoreFailed()));
    }

    [Test]
    public async Task RestoringGivesAutosavedFileName()
    {
        using var fixture = new Fixture();
        fixture.Keep(FileNameKey, "mill.vson");

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<WorkingCopy>)new Restored<WorkingCopy>(WorkingCopy.Empty with
        {
            FileName = new KnownFileName("mill.vson")
        })));
    }

    [Test]
    public async Task StoringWritesFileName()
    {
        using var fixture = new Fixture();

        await fixture.Autosave.Store(WorkingCopy.Empty with { FileName = new KnownFileName("mill.vson") });

        Assert.That(fixture.WrittenTo(FileNameKey), Is.EqualTo(["mill.vson"]));
    }

    [Test]
    public async Task RestoringGivesAutosavedUnsavedChanges()
    {
        using var fixture = new Fixture();
        fixture.Keep(UnsavedChangesKey, bool.TrueString);

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo((RestoreResult<WorkingCopy>)new Restored<WorkingCopy>(WorkingCopy.Empty with { HasUnsavedChanges = true })));
    }

    [Test]
    public async Task StoringWritesUnsavedChanges()
    {
        using var fixture = new Fixture();

        await fixture.Autosave.Store(WorkingCopy.Empty with { HasUnsavedChanges = true });

        Assert.That(fixture.WrittenTo(UnsavedChangesKey), Is.EqualTo([bool.TrueString]));
    }

    [Test]
    public async Task StoringWithoutFileNameRemovesStoredFileName()
    {
        using var fixture = new Fixture();

        await fixture.Autosave.Store(WorkingCopy.Empty);

        Assert.That(fixture.IsRemoved(FileNameKey), Is.True);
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
            _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
            _context.Services.AddSingleton<SaveWorkingCopy>();
            Autosave = _context.Services.GetRequiredService<SaveWorkingCopy>();
        }

        public StubDocumentSerializer Serializer { get; } = new();

        public SaveWorkingCopy Autosave { get; }

        public void Keep(string key, string text)
            => _localStorage.Setup<string?>("read", key).SetResult(text);

        public IReadOnlyList<object?> WrittenTo(string key)
            =>
            [
                .. _localStorage.Invocations["write"]
                    .Where(write => Equals(write.Arguments[0], key))
                    .Select(write => write.Arguments[1])
            ];

        public bool IsRemoved(string key)
            => _localStorage.Invocations["remove"].Any(remove => Equals(remove.Arguments[0], key));

        public void Dispose()
            => _context.Dispose();
    }
}
