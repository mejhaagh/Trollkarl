using Trollkarl.Model;
using Trollkarl.Model.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class HomeTests
{
    [Test]
    public void LoadingFileReplacesDocument()
    {
        using var fixture = new HomeFixture();
        fixture.Serializer.LoadResult = new Loaded(Document.Empty with
        {
            Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
        });

        fixture.LoadFile("mill.vson");

        Assert.That(fixture.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void LoadingFileThatFailsKeepsDocument()
    {
        using var fixture = new HomeFixture();
        fixture.Serializer.LoadResult = new Failed("The file is not a valid mystery.");
        fixture.TypeTitle("The Drowned Mill");

        fixture.LoadFile("broken.vson");

        Assert.That(fixture.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void SavingAfterLoadingOffersLoadedFileName()
    {
        using var fixture = new HomeFixture();
        fixture.LoadFile("mill.vson");

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("mill"));
    }

    [Test]
    public void SavingOffersTitleAsFileName()
    {
        using var fixture = new HomeFixture();
        fixture.TypeTitle("The Drowned Mill");

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void SavingUntitledMysteryOffersUnnamedFileName()
    {
        using var fixture = new HomeFixture();

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("Unnamed mystery"));
    }

    [Test]
    public void SavingAgainOffersLastFileName()
    {
        using var fixture = new HomeFixture();
        fixture.ClickSave();
        fixture.TypeFileName("mill-draft");
        fixture.ConfirmSaving();
        fixture.TypeTitle("The Drowned Mill");

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("mill-draft"));
    }

    [Test]
    public void SavingDownloadsFileWithChosenName()
    {
        using var fixture = new HomeFixture();
        fixture.TypeTitle("The Drowned Mill");
        fixture.ClickSave();

        fixture.ConfirmSaving();

        Assert.That(fixture.DownloadedFileName, Is.EqualTo("The Drowned Mill.vson"));
    }

    [Test]
    public void SavingSerializesCurrentDocument()
    {
        using var fixture = new HomeFixture();
        fixture.TypeTitle("The Drowned Mill");
        fixture.ClickSave();

        fixture.ConfirmSaving();

        Assert.That(fixture.Serializer.SavedDocument?.Mystery.Title, Is.EqualTo("The Drowned Mill"));
    }
}
