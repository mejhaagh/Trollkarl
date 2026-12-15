namespace Trollkarl.Tests.Components.Platform;

internal sealed class SaveFileButtonTests
{
    [Test]
    public void ClickingOffersGivenFileName()
    {
        using var fixture = new SaveFileButtonFixture("The Drowned Mill");

        fixture.Click();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void DisabledButtonCannotBeClicked()
    {
        using var fixture = new SaveFileButtonFixture("The Drowned Mill", isEnabled: false);

        Assert.That(fixture.IsEnabled, Is.False);
    }

    [Test]
    public void SavingWritesContent()
    {
        using var fixture = new SaveFileButtonFixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.IsWritten, Is.True);
    }

    [Test]
    public void SavingRunsAsBusyWork()
    {
        using var fixture = new SaveFileButtonFixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.IsBusy, Is.True);
    }

    [Test]
    public void SavingDownloadsUnderChosenName()
    {
        using var fixture = new SaveFileButtonFixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.DownloadedFileName, Is.EqualTo("The Drowned Mill.vson"));
    }

    [Test]
    public void SavingReportsSavedFileName()
    {
        using var fixture = new SaveFileButtonFixture("The Drowned Mill");
        fixture.Click();

        fixture.ConfirmSaving();

        Assert.That(fixture.SavedFileName, Is.EqualTo("The Drowned Mill.vson"));
    }
}
