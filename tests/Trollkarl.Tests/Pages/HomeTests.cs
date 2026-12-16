using Trollkarl.Model;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class HomeTests
{
    [Test]
    public void LoadingFileReplacesDocument()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.Serializer.LoadResult = new Loaded(Document.Empty with
        {
            Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
        });

        fixture.LoadFile("mill.vson");

        Assert.That(fixture.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void LoadingFileThatFailsKeepsDocument()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.Serializer.LoadResult = new Failed("The file is not a valid mystery.");
        fixture.TypeTitle("The Drowned Mill");

        fixture.LoadFile("broken.vson");

        Assert.That(fixture.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void SavingAfterLoadingOffersLoadedFileName()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.LoadFile("mill.vson");
        fixture.TypeTitle("The Drowned Mill");

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("mill"));
    }

    [Test]
    public void SavingOffersTitleAsFileName()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void SavingUntitledMysteryOffersUnnamedFileName()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");
        fixture.TypeTitle(string.Empty);

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("Unnamed mystery"));
    }

    [Test]
    public void SavingAgainOffersLastFileName()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");
        fixture.ClickSave();
        fixture.TypeFileName("mill-draft");
        fixture.ConfirmSaving();
        fixture.TypeTitle("The Flooded Mill");

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("mill-draft"));
    }

    [Test]
    public void SavingSerializesCurrentDocument()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");
        fixture.ClickSave();

        fixture.ConfirmSaving();

        Assert.That(fixture.Serializer.SavedDocument?.Mystery.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void SavingIsUnavailableWithoutChanges()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        Assert.That(fixture.IsSaveEnabled, Is.False);
    }

    [Test]
    public void SavingIsAvailableAfterEditing()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.IsSaveEnabled, Is.True);
    }

    [Test]
    public void SavingIsUnavailableAfterSaving()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");
        fixture.ClickSave();

        fixture.ConfirmSaving();

        Assert.That(fixture.IsSaveEnabled, Is.False);
    }

    [Test]
    public void StartingRestoresAutosavedDocument()
    {
        using var fixture = HomeFixture.WithAutosave(WorkingCopy.Empty with
        {
            Document = Document.Empty with
            {
                Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
            }
        });

        Assert.That(fixture.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void SavingAfterStartingOffersAutosavedFileName()
    {
        using var fixture = HomeFixture.WithAutosave(WorkingCopy.Empty with
        {
            FileName = new KnownFileName("mill.vson"),
            HasUnsavedChanges = true
        });

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("mill"));
    }

    [Test]
    public void EditingAutosavesDocument()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.Autosave.StoredWorkingCopy?.Document.Mystery.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void LoadingFileAutosavesDocumentAndFileName()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        var document = Document.Empty with
        {
            Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
        };
        fixture.Serializer.LoadResult = new Loaded(document);

        fixture.LoadFile("mill.vson");

        Assert.That(fixture.Autosave.StoredWorkingCopy, Is.EqualTo(new WorkingCopy(document, new KnownFileName("mill.vson"), false)));
    }

    [Test]
    public void SavingAutosavesFileName()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");
        fixture.ClickSave();
        fixture.TypeFileName("mill-draft");

        fixture.ConfirmSaving();

        Assert.That(fixture.Autosave.StoredWorkingCopy?.FileName, Is.EqualTo((FileName)new KnownFileName("mill-draft.vson")));
    }

    [Test]
    public void LoadingAfterEditingRequiresConfirmation()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.IsLoadingConfirmationRequired, Is.True);
    }

    [Test]
    public void LoadingAfterLoadingRequiresNoConfirmation()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");

        fixture.LoadFile("mill.vson");

        Assert.That(fixture.IsLoadingConfirmationRequired, Is.False);
    }

    [Test]
    public void LoadingAfterSavingRequiresNoConfirmation()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");
        fixture.ClickSave();

        fixture.ConfirmSaving();

        Assert.That(fixture.IsLoadingConfirmationRequired, Is.False);
    }

    [Test]
    public void StartingNewReplacesWorkingCopyWithEmptyOne()
    {
        using var fixture = HomeFixture.WithAutosave(new WorkingCopy(
            Document.Empty with
            {
                Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
            },
            new KnownFileName("mill.vson"),
            false));

        fixture.ClickNew();

        Assert.That(fixture.Autosave.StoredWorkingCopy, Is.EqualTo(WorkingCopy.Empty));
    }

    [Test]
    public void StartingNewShowsEmptyMystery()
    {
        using var fixture = HomeFixture.WithAutosave(WorkingCopy.Empty with
        {
            Document = Document.Empty with
            {
                Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
            }
        });

        fixture.ClickNew();

        Assert.That(fixture.Title, Is.Empty);
    }

    [Test]
    public void StartingNewIsUnavailableForEmptyDocument()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        Assert.That(fixture.IsNewEnabled, Is.False);
    }

    [Test]
    public void StartingNewIsAvailableAfterEditing()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.IsNewEnabled, Is.True);
    }

    [Test]
    public void StartingNewIsUnavailableAfterUndoingEdits()
    {
        using var fixture = HomeFixture.WithoutAutosave();
        fixture.TypeTitle("The Drowned Mill");

        fixture.TypeTitle(string.Empty);

        Assert.That(fixture.IsNewEnabled, Is.False);
    }

    [Test]
    public void StartingNewAfterEditingRequiresConfirmation()
    {
        using var fixture = HomeFixture.WithoutAutosave();

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.IsNewConfirmationRequired, Is.True);
    }

    [Test]
    public void StartingWithUnreadableAutosaveShowsEmptyMystery()
    {
        using var fixture = HomeFixture.WithUnreadableAutosave();

        Assert.That(fixture.Title, Is.Empty);
    }
}
