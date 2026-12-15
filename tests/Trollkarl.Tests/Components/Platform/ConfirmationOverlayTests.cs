namespace Trollkarl.Tests.Components.Platform;

internal sealed class ConfirmationOverlayTests
{
    [Test]
    public void OpeningShowsOverlay()
    {
        using var fixture = new ConfirmationOverlayFixture();

        fixture.Open();

        Assert.That(fixture.IsShown, Is.True);
    }

    [Test]
    public void OverlayShowsMessage()
    {
        using var fixture = new ConfirmationOverlayFixture();

        fixture.Open();

        Assert.That(fixture.Message, Is.EqualTo("Unsaved changes will be lost."));
    }

    [Test]
    public void ConfirmingClosesOverlayAndReportsConfirmation()
    {
        using var fixture = new ConfirmationOverlayFixture();
        fixture.Open();

        fixture.Confirm();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fixture.IsClosed, Is.True, "closed");
            Assert.That(fixture.IsConfirmed, Is.True, "confirmed");
        }
    }

    [Test]
    public void CancellingClosesOverlayWithoutConfirming()
    {
        using var fixture = new ConfirmationOverlayFixture();
        fixture.Open();

        fixture.Cancel();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fixture.IsClosed, Is.True, "closed");
            Assert.That(fixture.IsConfirmed, Is.False, "confirmed");
        }
    }
}
