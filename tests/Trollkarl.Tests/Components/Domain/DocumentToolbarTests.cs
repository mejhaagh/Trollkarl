using Trollkarl.Model;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Components.Domain;

internal sealed class DocumentToolbarTests
{
    private static readonly Document Mill = Document.Empty with
    {
        Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
    };

    private static readonly WorkingCopy Edited = new(Mill, new NoFileName(), true);

    private static readonly WorkingCopy Saved = new(Mill, new KnownFileName("mill.vson"), false);

    [Test]
    public void LoadingFileGivesSavedWorkingCopyOfLoadedDocument()
    {
        using DocumentToolbarFixture fixture = new(WorkingCopy.Empty);
        fixture.Serializer.LoadResult = new Loaded(Mill);

        fixture.LoadFile("mill.vson");

        Assert.That(fixture.Value, Is.EqualTo(Saved));
    }

    [Test]
    public void LoadingFileThatFailsKeepsWorkingCopy()
    {
        using DocumentToolbarFixture fixture = new(Edited);
        fixture.Serializer.LoadResult = new Failed("The file is not a valid mystery.");

        fixture.LoadFile("broken.vson");

        Assert.That(fixture.Value, Is.EqualTo(Edited));
    }

    [Test]
    public void LoadingWithUnsavedChangesRequiresConfirmation()
    {
        using DocumentToolbarFixture fixture = new(Edited);

        Assert.That(fixture.IsLoadingConfirmationRequired, Is.True);
    }

    [Test]
    public void LoadingWithoutUnsavedChangesRequiresNoConfirmation()
    {
        using DocumentToolbarFixture fixture = new(Saved);

        Assert.That(fixture.IsLoadingConfirmationRequired, Is.False);
    }

    [Test]
    public void SavingOffersFileName()
    {
        using DocumentToolbarFixture fixture = new(Saved with { HasUnsavedChanges = true });

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("mill"));
    }

    [Test]
    public void SavingWithoutFileNameOffersTitle()
    {
        using DocumentToolbarFixture fixture = new(Edited);

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo(DocumentToolbarFixture.Title));
    }

    [Test]
    public void SavingSerializesDocument()
    {
        using DocumentToolbarFixture fixture = new(Edited);
        fixture.ClickSave();

        fixture.ConfirmSaving();

        Assert.That(fixture.Serializer.SavedDocument, Is.EqualTo(Mill));
    }

    [Test]
    public void SavingGivesSavedWorkingCopyWithChosenFileName()
    {
        using DocumentToolbarFixture fixture = new(Edited);
        fixture.ClickSave();
        fixture.TypeFileName("mill");

        fixture.ConfirmSaving();

        Assert.That(fixture.Value, Is.EqualTo(Saved));
    }

    [Test]
    public void SavingIsUnavailableWithoutUnsavedChanges()
    {
        using DocumentToolbarFixture fixture = new(Saved);

        Assert.That(fixture.IsSaveEnabled, Is.False);
    }

    [Test]
    public void SavingIsAvailableWithUnsavedChanges()
    {
        using DocumentToolbarFixture fixture = new(Edited);

        Assert.That(fixture.IsSaveEnabled, Is.True);
    }

    [Test]
    public void StartingNewGivesEmptyWorkingCopy()
    {
        using DocumentToolbarFixture fixture = new(Saved);

        fixture.ClickNew();

        Assert.That(fixture.Value, Is.EqualTo(WorkingCopy.Empty));
    }

    [Test]
    public void StartingNewIsUnavailableForEmptyDocument()
    {
        using DocumentToolbarFixture fixture = new(WorkingCopy.Empty);

        Assert.That(fixture.IsNewEnabled, Is.False);
    }

    [Test]
    public void StartingNewIsAvailableForDocumentWithContent()
    {
        using DocumentToolbarFixture fixture = new(Saved);

        Assert.That(fixture.IsNewEnabled, Is.True);
    }

    [Test]
    public void StartingNewWithUnsavedChangesRequiresConfirmation()
    {
        using DocumentToolbarFixture fixture = new(Edited);

        Assert.That(fixture.IsNewConfirmationRequired, Is.True);
    }
}
