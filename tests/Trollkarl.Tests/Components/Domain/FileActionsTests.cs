using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;
using Trollkarl.Tests.Storage;
using Document = Trollkarl.Model.Document;

namespace Trollkarl.Tests.Components.Domain;

internal sealed class FileActionsTests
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
        using Fixture fixture = new(WorkingCopy.Empty);
        fixture.Serializer.LoadResult = new Loaded(Mill);

        fixture.LoadFile("mill.vson");

        Assert.That(fixture.Value, Is.EqualTo(Saved));
    }

    [Test]
    public void LoadingFileThatFailsKeepsWorkingCopy()
    {
        using Fixture fixture = new(Edited);
        fixture.Serializer.LoadResult = new Failed("The file is not a valid mystery.");

        fixture.LoadFile("broken.vson");

        Assert.That(fixture.Value, Is.EqualTo(Edited));
    }

    [Test]
    public void LoadingWithUnsavedChangesRequiresConfirmation()
    {
        using Fixture fixture = new(Edited);

        Assert.That(fixture.IsLoadingConfirmationRequired, Is.True);
    }

    [Test]
    public void LoadingWithoutUnsavedChangesRequiresNoConfirmation()
    {
        using Fixture fixture = new(Saved);

        Assert.That(fixture.IsLoadingConfirmationRequired, Is.False);
    }

    [Test]
    public void SavingOffersFileName()
    {
        using Fixture fixture = new(Saved with { HasUnsavedChanges = true });

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo("mill"));
    }

    [Test]
    public void SavingWithoutFileNameOffersTitle()
    {
        using Fixture fixture = new(Edited);

        fixture.ClickSave();

        Assert.That(fixture.OfferedFileName, Is.EqualTo(Fixture.Title));
    }

    [Test]
    public void SavingSerializesDocument()
    {
        using Fixture fixture = new(Edited);
        fixture.ClickSave();

        fixture.ConfirmSaving();

        Assert.That(fixture.Serializer.SavedDocument, Is.EqualTo(Mill));
    }

    [Test]
    public void SavingGivesSavedWorkingCopyWithChosenFileName()
    {
        using Fixture fixture = new(Edited);
        fixture.ClickSave();
        fixture.TypeFileName("mill");

        fixture.ConfirmSaving();

        Assert.That(fixture.Value, Is.EqualTo(Saved));
    }

    [Test]
    public void SavingIsUnavailableWithoutUnsavedChanges()
    {
        using Fixture fixture = new(Saved);

        Assert.That(fixture.IsSaveEnabled, Is.False);
    }

    [Test]
    public void SavingIsAvailableWithUnsavedChanges()
    {
        using Fixture fixture = new(Edited);

        Assert.That(fixture.IsSaveEnabled, Is.True);
    }

    [Test]
    public void StartingNewGivesEmptyWorkingCopy()
    {
        using Fixture fixture = new(Saved);

        fixture.ClickNew();

        Assert.That(fixture.Value, Is.EqualTo(WorkingCopy.Empty));
    }

    [Test]
    public void StartingNewIsUnavailableForEmptyDocument()
    {
        using Fixture fixture = new(WorkingCopy.Empty);

        Assert.That(fixture.IsNewEnabled, Is.False);
    }

    [Test]
    public void StartingNewIsAvailableForDocumentWithContent()
    {
        using Fixture fixture = new(Saved);

        Assert.That(fixture.IsNewEnabled, Is.True);
    }

    [Test]
    public void StartingNewWithUnsavedChangesRequiresConfirmation()
    {
        using Fixture fixture = new(Edited);

        Assert.That(fixture.IsNewConfirmationRequired, Is.True);
    }

    private sealed class Fixture : IDisposable
    {
        public const string Title = "The Drowned Mill";

        private readonly BunitContext _context = new();
        private readonly IRenderedComponent<FileActions> _actions;

        public Fixture(WorkingCopy workingCopy)
        {
            Value = workingCopy;
            _context.JSInterop.Mode = JSRuntimeMode.Loose;
            _context.Services.AddPlatformServices();
            _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
            _actions = _context.Render<FileActions>(parameters => parameters
                .Add(actions => actions.Title, Title)
                .Bind(actions => actions.Value, Value, changed => Value = changed));
        }

        public StubDocumentSerializer Serializer { get; } = new();

        public WorkingCopy Value { get; private set; }

        public string? OfferedFileName => _actions.Find("#file-name").GetAttribute("value");

        public bool IsSaveEnabled => !SaveButton.HasAttribute("disabled");

        public bool IsNewEnabled => !NewButton.Find("button").HasAttribute("disabled");

        public bool IsLoadingConfirmationRequired => _actions.FindComponent<OpenFileButton>().Instance.IsConfirmationRequired;

        public bool IsNewConfirmationRequired => NewButton.Instance.IsConfirmationRequired;

        private IRenderedComponent<ConfirmingButton> NewButton => _actions
            .FindComponents<ConfirmingButton>()
            .Single(button => button.Instance.Label == "New");

        private IElement SaveButton => _actions.FindComponent<SaveFileButton>().Find("button");

        public void LoadFile(string fileName)
            => _actions.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", fileName));

        public void ClickSave()
            => SaveButton.Click();

        public void ClickNew()
            => NewButton.Find("button").Click();

        public void TypeFileName(string fileName)
            => _actions.Find("#file-name").Input(fileName);

        public void ConfirmSaving()
            => _actions.Find("dialog[aria-label='Save mystery'] form").Submit();

        public void Dispose()
            => _context.Dispose();
    }
}
