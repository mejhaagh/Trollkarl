using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage;

internal sealed class AutosaveTests
{
    [Test]
    public async Task RestoringUnreadableAutosaveGivesEmptyDocument()
    {
        using BunitContext context = new();
        context.JSInterop
            .SetupModule("./js/local-storage.js")
            .Setup<string?>("read", "trollkarl/document")
            .SetResult("{}");
        context.Services.AddPlatformServices();
        context.Services.AddSingleton<IDocumentSerializer>(new StubDocumentSerializer
        {
            LoadResult = new Failed("The file is not a valid mystery.")
        });
        context.Services.AddSingleton<Autosave>();
        var autosave = context.Services.GetRequiredService<Autosave>();

        var restored = await autosave.Restore();

        Assert.That(restored, Is.EqualTo(Document.Empty));
    }
}
