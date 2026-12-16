using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform.Services;

internal sealed class BusyTests
{
    [Test]
    public async Task RunningAnnouncesRunBeforeWork()
    {
        var busy = CreateBusy();
        List<string> steps = [];
        using var subscription = busy.Runs.Subscribe(
            _ => steps.Add("announced"));

        await busy.Run(() =>
        {
            steps.Add("work");
            return Task.CompletedTask;
        });

        Assert.That(steps, Is.EqualTo(["announced", "work"]));
    }

    [Test]
    public async Task FinishedWorkCompletesRun()
    {
        var busy = CreateBusy();
        var isCompleted = false;
        using var subscription = busy.Runs.Subscribe(
            run => run.Subscribe(
                _ => { },
                () => isCompleted = true));

        await busy.Run(() => Task.CompletedTask);

        Assert.That(isCompleted, Is.True);
    }

    [Test]
    public void FailingWorkFailsRun()
    {
        var busy = CreateBusy();
        Exception? failure = null;
        using var subscription = busy.Runs.Subscribe(
            run => run.Subscribe(
                _ => { },
                error => failure = error));

        _ = busy.Run(() => throw new InvalidOperationException());

        Assert.That(failure, Is.InstanceOf<InvalidOperationException>());
    }

    private static Busy CreateBusy()
        => new();
}
