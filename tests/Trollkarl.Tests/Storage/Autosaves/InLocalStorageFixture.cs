using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;
using Trollkarl.Tests.Storage;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class InLocalStorageFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _localStorage;

    public InLocalStorageFixture()
    {
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _localStorage = _context.JSInterop.SetupModule("./js/local-storage.js");
        _context.Services.AddPlatformServices();
        _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
        _context.Services.AddSingleton<InLocalStorage>();
        Autosave = _context.Services.GetRequiredService<InLocalStorage>();
    }

    public StubDocumentSerializer Serializer { get; } = new();

    public InLocalStorage Autosave { get; }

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
