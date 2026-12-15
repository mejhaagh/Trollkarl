using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage;

internal sealed class AutosaveFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _localStorage;

    public AutosaveFixture()
    {
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _localStorage = _context.JSInterop.SetupModule("./js/local-storage.js");
        _context.Services.AddPlatformServices();
        _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
        _context.Services.AddSingleton<Autosave>();
        Autosave = _context.Services.GetRequiredService<Autosave>();
    }

    public StubDocumentSerializer Serializer { get; } = new();

    public Autosave Autosave { get; }

    public void Keep(string key, string text)
        => _localStorage.Setup<string?>("read", key).SetResult(text);

    public IReadOnlyList<object?> WrittenTo(string key)
        => _localStorage.Invocations["write"]
            .Where(write => Equals(write.Arguments[0], key))
            .Select(write => write.Arguments[1])
            .ToList();

    public bool IsRemoved(string key)
        => _localStorage.Invocations["remove"].Any(remove => Equals(remove.Arguments[0], key));

    public void Dispose()
        => _context.Dispose();
}
