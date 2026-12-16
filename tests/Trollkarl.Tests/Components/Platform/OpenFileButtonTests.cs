using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class OpenFileButtonTests
{
    [Test]
    public void ChoosingFileReportsItsName()
    {
        using BunitContext context = new();
        string? openedName = null;
        var button = RenderOpenFileButton(context, file =>
        {
            openedName = file.Name;
            return Task.CompletedTask;
        });

        button.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", "mill.vson"));

        Assert.That(openedName, Is.EqualTo("mill.vson"));
    }

    [Test]
    public void ChoosingFileReportsItsContent()
    {
        using BunitContext context = new();
        string? openedContent = null;
        var button = RenderOpenFileButton(context, async file =>
        {
            using var reader = new StreamReader(file.Content);
            openedContent = await reader.ReadToEndAsync();
        });

        button.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", "mill.vson"));

        Assert.That(openedContent, Is.EqualTo("{}"));
    }

    [Test]
    public void ChoosingFileOpensItAsBusyWork()
    {
        using BunitContext context = new();
        var button = RenderOpenFileButton(context, _ => Task.CompletedTask);
        var isBusy = false;
        using var subscription = context.Services.GetRequiredService<Busy>().Runs.Subscribe(_ => isBusy = true);

        button.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", "mill.vson"));

        Assert.That(isBusy, Is.True);
    }

    [Test]
    public void PickerOffersAcceptedFileTypes()
    {
        using BunitContext context = new();

        var button = RenderOpenFileButton(context, _ => Task.CompletedTask);

        Assert.That(button.Find("input[type='file']").GetAttribute("accept"), Is.EqualTo(".vson"));
    }

    [Test]
    public void ClickingShowsPicker()
    {
        using BunitContext context = new();
        var filePickers = context.JSInterop.SetupModule("./js/file-pickers.js");
        var button = RenderOpenFileButton(context, _ => Task.CompletedTask);

        button.Find("button").Click();

        Assert.That(filePickers.Invocations["show"], Has.Count.EqualTo(1));
    }

    [Test]
    public void ClickingAsksForConfirmationBeforeShowingPickerWhenRequired()
    {
        using BunitContext context = new();
        var overlays = context.JSInterop.SetupModule("./js/overlays.js");
        var filePickers = context.JSInterop.SetupModule("./js/file-pickers.js");
        var button = RenderOpenFileButton(context, _ => Task.CompletedTask, isConfirmationRequired: true);

        button.Find("button").Click();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(overlays.Invocations["show"], Has.Count.EqualTo(1), "confirmation shown");
            Assert.That(filePickers.Invocations["show"], Is.Empty, "picker shown");
        }
    }

    [Test]
    public void ConfirmingShowsPicker()
    {
        using BunitContext context = new();
        var filePickers = context.JSInterop.SetupModule("./js/file-pickers.js");
        var button = RenderOpenFileButton(context, _ => Task.CompletedTask, isConfirmationRequired: true);
        button.Find("button").Click();

        button.Find("dialog form").Submit();

        Assert.That(filePickers.Invocations["show"], Has.Count.EqualTo(1));
    }

    [Test]
    public void DisabledButtonCannotBeClicked()
    {
        using BunitContext context = new();

        var button = RenderOpenFileButton(context, _ => Task.CompletedTask, isEnabled: false);

        Assert.That(button.Find("button").HasAttribute("disabled"), Is.True);
    }

    private static IRenderedComponent<OpenFileButton> RenderOpenFileButton(BunitContext context,
        Func<OpenedFile, Task> onOpen, bool isConfirmationRequired = false, bool isEnabled = true)
    {
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddPlatformServices();
        return context.Render<OpenFileButton>(parameters => parameters
            .Add(button => button.Label, "Load")
            .Add(button => button.Accept, ".vson")
            .Add(button => button.IsConfirmationRequired, isConfirmationRequired)
            .Add(button => button.ConfirmationTitle, "Load mystery")
            .Add(button => button.ConfirmationMessage, "Unsaved changes will be lost.")
            .Add(button => button.IsEnabled, isEnabled)
            .Add(button => button.OnOpen, onOpen));
    }
}
