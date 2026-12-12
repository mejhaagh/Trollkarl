namespace Trollkarl.Tests.Pages;

internal sealed class HomeTests
{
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
