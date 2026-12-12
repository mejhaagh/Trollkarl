using Microsoft.AspNetCore.Components.Forms;
using Trollkarl.Components.Platform;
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
    public void PickerOffersAcceptedFileTypes()
    {
        using BunitContext context = new();

        var button = RenderOpenFileButton(context, _ => Task.CompletedTask);

        Assert.That(button.Find("input[type='file']").GetAttribute("accept"), Is.EqualTo(".vson"));
    }

    private static IRenderedComponent<OpenFileButton> RenderOpenFileButton(BunitContext context, Func<OpenedFile, Task> onOpen)
    {
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        return context.Render<OpenFileButton>(parameters => parameters
            .Add(button => button.Label, "Load")
            .Add(button => button.Accept, ".vson")
            .Add(button => button.OnOpen, onOpen));
    }
}
