using Trollkarl.Model;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class HomeTests
{
    private static readonly WorkingCopy Mill = WorkingCopy.Empty with
    {
        Document = Document.Empty with
        {
            Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
        },
        FileName = new KnownFileName("mill.vson")
    };

    [Test]
    public void StartingRestoresAutosavedWorkingCopy()
    {
        using var fixture = HomeFixture.WithAutosave(Mill);

        Assert.That(fixture.ToolbarValue, Is.EqualTo(Mill));
    }

    [Test]
    public void StartingShowsAutosavedDocument()
    {
        using var fixture = HomeFixture.WithAutosave(Mill);

        Assert.That(fixture.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void StartingWithUnreadableAutosaveShowsEmptyMystery()
    {
        using var fixture = HomeFixture.WithUnreadableAutosave();

        Assert.That(fixture.Title, Is.Empty);
    }

    [Test]
    public void EditingMarksUnsavedChanges()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.ToolbarValue.HasUnsavedChanges, Is.True);
    }

    [Test]
    public void EditingAutosavesDocument()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.Autosave.StoredWorkingCopy?.Document.Mystery.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void ToolbarIsTitledAfterMystery()
    {
        using var fixture = HomeFixture.WithAutosave(Mill);

        Assert.That(fixture.ToolbarTitle, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void ToolbarOfUntitledMysteryIsTitledUnnamed()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        Assert.That(fixture.ToolbarTitle, Is.EqualTo("Unnamed mystery"));
    }

    [Test]
    public void ChangingFromToolbarShowsNewDocument()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.ChangeFromToolbar(Mill);

        Assert.That(fixture.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void ChangingFromToolbarAutosavesWorkingCopy()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.ChangeFromToolbar(Mill);

        Assert.That(fixture.Autosave.StoredWorkingCopy, Is.EqualTo(Mill));
    }
}
