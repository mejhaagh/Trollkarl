using Trollkarl.Model.Storage;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Storage;

internal sealed class AutosaveTests
{
    private const string DocumentKey = "trollkarl/document";
    private const string FileNameKey = "trollkarl/file-name";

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
}
