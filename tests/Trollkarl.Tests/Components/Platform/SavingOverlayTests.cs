namespace Trollkarl.Tests.Components.Platform;

internal sealed class SavingOverlayTests
{
    [Test]
    public void OpeningShowsOverlay()
    {
        using var fixture = new SavingOverlayFixture();

        fixture.Open("The Drowned Mill");

        Assert.That(fixture.IsShown, Is.True);
    }

    [Test]
    public void OpeningFillsInGivenName()
    {
        using var fixture = new SavingOverlayFixture();

        fixture.Open("The Drowned Mill");

        Assert.That(fixture.Name, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void OpeningFillsInGivenNameWithoutExtension()
    {
        using var fixture = new SavingOverlayFixture();

        fixture.Open("mill-draft.vson");

        Assert.That(fixture.Name, Is.EqualTo("mill-draft"));
    }

    [Test]
    public void SavingReportsNameWithExtension()
    {
        using var fixture = new SavingOverlayFixture();
        fixture.Open("The Drowned Mill");

        fixture.Save();

        Assert.That(fixture.SavedName, Is.EqualTo("The Drowned Mill.vson"));
    }

    [Test]
    public void SavingReportsTypedName()
    {
        using var fixture = new SavingOverlayFixture();
        fixture.Open("The Drowned Mill");
        fixture.Type("mill-draft");

        fixture.Save();

        Assert.That(fixture.SavedName, Is.EqualTo("mill-draft.vson"));
    }

    [Test]
    public void SavingNameThatEndsInExtensionKeepsSingleExtension()
    {
        using var fixture = new SavingOverlayFixture();
        fixture.Open("mill.VSON");

        fixture.Save();

        Assert.That(fixture.SavedName, Is.EqualTo("mill.VSON"));
    }

    [Test]
    public void SavingClosesOverlay()
    {
        using var fixture = new SavingOverlayFixture();
        fixture.Open("The Drowned Mill");

        fixture.Save();

        Assert.That(fixture.IsClosed, Is.True);
    }

    [Test]
    public void CancellingClosesOverlayWithoutSaving()
    {
        using var fixture = new SavingOverlayFixture();
        fixture.Open("The Drowned Mill");

        fixture.Cancel();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fixture.IsClosed, Is.True, "closed");
            Assert.That(fixture.SavedName, Is.Null, "saved name");
        }
    }

    [Test]
    public void BlankNameCannotBeSaved()
    {
        using var fixture = new SavingOverlayFixture();
        fixture.Open("The Drowned Mill");

        fixture.Type("  ");

        Assert.That(fixture.IsSaveDisabled, Is.True);
    }
}
