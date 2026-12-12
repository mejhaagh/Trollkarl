using Microsoft.AspNetCore.Components.Forms;
using Trollkarl.Components.Platform;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class OpenFileButtonTests
{
    [Test]
    public void ChoosingFileReportsIt()
    {
        using BunitContext context = new();
        IBrowserFile? opened = null;
        var button = RenderOpenFileButton(context, file => opened = file);

        button.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", "mill.vson"));

        Assert.That(opened?.Name, Is.EqualTo("mill.vson"));
    }

    [Test]
    public void PickerOffersAcceptedFileTypes()
    {
        using BunitContext context = new();

        var button = RenderOpenFileButton(context, _ => { });

        Assert.That(button.Find("input[type='file']").GetAttribute("accept"), Is.EqualTo(".vson"));
    }

    private static IRenderedComponent<OpenFileButton> RenderOpenFileButton(BunitContext context, Action<IBrowserFile> onOpen)
    {
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        return context.Render<OpenFileButton>(parameters => parameters
            .Add(button => button.Label, "Load")
            .Add(button => button.Accept, ".vson")
            .Add(button => button.OnOpen, onOpen));
    }
}
