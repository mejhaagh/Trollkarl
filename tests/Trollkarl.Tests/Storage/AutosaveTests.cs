using Trollkarl.Model.Storage;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Storage;

internal sealed class AutosaveTests
{
    private const string DocumentKey = "trollkarl/document";
    private const string FileNameKey = "trollkarl/file-name";
    private const string UnsavedChangesKey = "trollkarl/unsaved-changes";

    [Test]
    public async Task RestoringUnreadableAutosaveGivesEmptyWorkingCopy()
    {
        using var fixture = new AutosaveFixture();
        fixture.Serializer.LoadResult = new Failed("The file is not a valid mystery.");
        fixture.Keep(DocumentKey, "{}");

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored, Is.EqualTo(WorkingCopy.Empty));
    }

    [Test]
    public async Task RestoringGivesAutosavedFileName()
    {
        using var fixture = new AutosaveFixture();
        fixture.Keep(FileNameKey, "mill.vson");

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored.FileName, Is.EqualTo((FileName)new KnownFileName("mill.vson")));
    }

    [Test]
    public async Task StoringWritesFileName()
    {
        using var fixture = new AutosaveFixture();

        await fixture.Autosave.Store(WorkingCopy.Empty with { FileName = new KnownFileName("mill.vson") });

        Assert.That(fixture.WrittenTo(FileNameKey), Is.EqualTo(new[] { "mill.vson" }));
    }

    [Test]
    public async Task RestoringGivesAutosavedUnsavedChanges()
    {
        using var fixture = new AutosaveFixture();
        fixture.Keep(UnsavedChangesKey, bool.TrueString);

        var restored = await fixture.Autosave.Restore();

        Assert.That(restored.HasUnsavedChanges, Is.True);
    }

    [Test]
    public async Task StoringWritesUnsavedChanges()
    {
        using var fixture = new AutosaveFixture();

        await fixture.Autosave.Store(WorkingCopy.Empty with { HasUnsavedChanges = true });

        Assert.That(fixture.WrittenTo(UnsavedChangesKey), Is.EqualTo(new[] { bool.TrueString }));
    }

    [Test]
    public async Task StoringWithoutFileNameRemovesStoredFileName()
    {
        using var fixture = new AutosaveFixture();

        await fixture.Autosave.Store(WorkingCopy.Empty);

        Assert.That(fixture.IsRemoved(FileNameKey), Is.True);
    }
}
