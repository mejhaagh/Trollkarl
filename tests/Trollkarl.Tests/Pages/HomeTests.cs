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

        Assert.That(fixture.ViewValue, Is.EqualTo(Mill));
    }

    [Test]
    public void StartingWithUnreadableAutosaveGivesEmptyWorkingCopy()
    {
        using var fixture = HomeFixture.WithUnreadableAutosave();

        Assert.That(fixture.ViewValue, Is.EqualTo(WorkingCopy.Empty));
    }

    [Test]
    public void ViewIsTitledAfterMystery()
    {
        using var fixture = HomeFixture.WithAutosave(Mill);

        Assert.That(fixture.ViewTitle, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void ViewOfUntitledMysteryIsTitledUnnamed()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        Assert.That(fixture.ViewTitle, Is.EqualTo("Unnamed mystery"));
    }

    [Test]
    public void ChangingFromViewGivesViewNewWorkingCopy()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.ChangeFromView(Mill);

        Assert.That(fixture.ViewValue, Is.EqualTo(Mill));
    }

    [Test]
    public void ChangingFromViewAutosavesWorkingCopy()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.ChangeFromView(Mill);

        Assert.That(fixture.Autosave.StoredWorkingCopy, Is.EqualTo(Mill));
    }

    [Test]
    public void StartingShowsEditView()
    {
        using var fixture = HomeFixture.WithAutosave(Mill);

        Assert.That(fixture.IsEditing, Is.True);
    }

    [Test]
    public void OpeningViewFromEditViewShowsIt()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.OpenPlaceholder();

        Assert.That(fixture.IsShowingPlaceholder, Is.True);
    }

    [Test]
    public void GoingBackShowsEditView()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.OpenPlaceholder();

        fixture.GoBack();

        Assert.That(fixture.IsEditing, Is.True);
    }

    [Test]
    public void GoingBackKeepsWorkingCopy()
    {
        using var fixture = HomeFixture.WithAutosave(Mill);
        fixture.OpenPlaceholder();

        fixture.GoBack();

        Assert.That(fixture.ViewValue, Is.EqualTo(Mill));
    }
}
