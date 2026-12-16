using Trollkarl.Model;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class EditViewTests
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
    public void EditingMysteryChangesDocument()
    {
        using EditViewFixture fixture = new(WorkingCopy.Empty);

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.Value.Document.Mystery.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void EditingCluesAndSecretsChangesDocument()
    {
        using EditViewFixture fixture = new(WorkingCopy.Empty);
        var empty = Model.CluesAndSecrets.Empty;
        var cluesAndSecrets = empty.AddLink(empty.Clues.Keys.First(), empty.Secrets.Keys.First());

        fixture.ChangeCluesAndSecrets(cluesAndSecrets);

        Assert.That(fixture.Value.Document.CluesAndSecrets, Is.EqualTo(cluesAndSecrets));
    }

    [Test]
    public void EditingMarksUnsavedChanges()
    {
        using EditViewFixture fixture = new(WorkingCopy.Empty);

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.Value.HasUnsavedChanges, Is.True);
    }

    [Test]
    public void ActionsGetTitle()
    {
        using EditViewFixture fixture = new(Mill);

        Assert.That(fixture.ActionsTitle, Is.EqualTo(EditViewFixture.Title));
    }

    [Test]
    public void ActionsGetWorkingCopy()
    {
        using EditViewFixture fixture = new(Mill);

        Assert.That(fixture.ActionsValue, Is.EqualTo(Mill));
    }

    [Test]
    public void ChangingFromActionsGivesTheirWorkingCopy()
    {
        using EditViewFixture fixture = new(WorkingCopy.Empty);

        fixture.ChangeFromActions(Mill);

        Assert.That(fixture.Value, Is.EqualTo(Mill));
    }
}
