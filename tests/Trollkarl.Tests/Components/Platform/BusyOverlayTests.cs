namespace Trollkarl.Tests.Components.Platform;

internal sealed class BusyOverlayTests
{
    [Test]
    public void StartingRunShowsOverlay()
    {
        using var fixture = new BusyOverlayFixture();

        _ = fixture.Run(() => new TaskCompletionSource().Task);

        Assert.That(fixture.IsShown, Is.True);
    }

    [Test]
    public void RunningKeepsOverlayOpen()
    {
        using var fixture = new BusyOverlayFixture();

        _ = fixture.Run(() => new TaskCompletionSource().Task);

        Assert.That(fixture.IsClosed, Is.False);
    }

    [Test]
    public async Task FinishingRunClosesOverlay()
    {
        using var fixture = new BusyOverlayFixture();

        await fixture.Run(() => Task.CompletedTask);

        Assert.That(() => fixture.IsClosed, Is.True.After(1).Seconds.PollEvery(10).MilliSeconds);
    }

    [Test]
    public void FailingRunClosesOverlay()
    {
        using var fixture = new BusyOverlayFixture();

        _ = fixture.Run(() => throw new InvalidOperationException());

        Assert.That(() => fixture.IsClosed, Is.True.After(1).Seconds.PollEvery(10).MilliSeconds);
    }
}
