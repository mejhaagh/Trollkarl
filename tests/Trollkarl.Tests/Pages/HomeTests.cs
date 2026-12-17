namespace Trollkarl.Tests.Pages;

internal sealed class HomeTests
{
    [Test]
    public void StartingShowsEditView()
    {
        using HomeFixture fixture = new();

        Assert.That(fixture.IsEditing, Is.True);
    }

    [Test]
    public void OpeningViewFromEditViewShowsIt()
    {
        using HomeFixture fixture = new();

        fixture.OpenPlaceholder();

        Assert.That(fixture.IsShowingPlaceholder, Is.True);
    }

    [Test]
    public void GoingBackShowsEditView()
    {
        using HomeFixture fixture = new();
        fixture.OpenPlaceholder();

        fixture.GoBack();

        Assert.That(fixture.IsEditing, Is.True);
    }
}
