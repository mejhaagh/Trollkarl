namespace Trollkarl.Tests.Components.Platform;

internal sealed class ConfirmingButtonTests
{
    [Test]
    public void ClickingWithoutConfirmationReportsClick()
    {
        using var fixture = new ConfirmingButtonFixture(isConfirmationRequired: false);

        fixture.Click();

        Assert.That(fixture.IsClicked, Is.True);
    }

    [Test]
    public void ClickingWithConfirmationAsksBeforeReportingClick()
    {
        using var fixture = new ConfirmingButtonFixture(isConfirmationRequired: true);

        fixture.Click();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(fixture.IsConfirmationShown, Is.True, "confirmation shown");
            Assert.That(fixture.IsClicked, Is.False, "clicked");
        }
    }

    [Test]
    public void DisabledButtonCannotBeClicked()
    {
        using var fixture = new ConfirmingButtonFixture(isConfirmationRequired: false, isEnabled: false);

        Assert.That(fixture.IsEnabled, Is.False);
    }

    [Test]
    public void ConfirmingReportsClick()
    {
        using var fixture = new ConfirmingButtonFixture(isConfirmationRequired: true);
        fixture.Click();

        fixture.Confirm();

        Assert.That(fixture.IsClicked, Is.True);
    }
}
