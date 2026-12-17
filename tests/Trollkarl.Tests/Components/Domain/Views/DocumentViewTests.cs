using Trollkarl.Model;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class DocumentViewTests
{
    private static readonly WorkingCopy Mill = Titled("The Drowned Mill");
    private static readonly WorkingCopy Church = Titled("The Hollow Church");

    [Test]
    public void ViewShowsActiveWorkingCopy()
    {
        using DocumentViewFixture fixture = new(Mill);

        Assert.That(fixture.ShownTitle, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void ChangingActiveDocumentShowsNewWorkingCopy()
    {
        using DocumentViewFixture fixture = new(Mill);

        fixture.ChangeActiveDocument(Church);

        Assert.That(fixture.ShownTitle, Is.EqualTo("The Hollow Church"));
    }

    [Test]
    public void ChangingFromViewChangesActiveDocument()
    {
        using DocumentViewFixture fixture = new(Mill);

        fixture.ChangeFromView(Church);

        Assert.That(fixture.ActiveWorkingCopy, Is.EqualTo(Church));
    }

    private static WorkingCopy Titled(string title)
        => WorkingCopy.Empty with
        {
            Document = Document.Empty with
            {
                Mystery = Mystery.Empty with { Title = title }
            }
        };
}
