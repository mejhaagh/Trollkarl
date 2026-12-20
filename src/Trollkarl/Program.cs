using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Reactive.Concurrency;
using Trollkarl;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddPlatformServices();
builder.Services.AddSingleton<IDocumentSerializer, DocumentSerializer>();
builder.Services.AddSingleton<IAutosave<WorkingCopy>>(ConfigureAutosave);
builder.Services.AddSingleton<ActiveDocument>();

var host = builder.Build();
await RestoreDocument(host.Services);
await host.RunAsync();

static Throttled<WorkingCopy> ConfigureAutosave(IServiceProvider services)
{
    var serializer = services.GetRequiredService<IDocumentSerializer>();
    var localStorage = services.GetRequiredService<LocalStorage>();
    var busy = services.GetRequiredService<Busy>();
    var core = new InLocalStorage(serializer, localStorage);
    var asBusy = new ShownAsBusy<WorkingCopy>(core, busy);
    var failsafe = new Failsafe<WorkingCopy>(asBusy);
    var throttled = new Throttled<WorkingCopy>(failsafe, TimeSpan.FromMilliseconds(500), DefaultScheduler.Instance);
    return throttled;
}

static Task RestoreDocument(IServiceProvider services) => services
    .GetRequiredService<ActiveDocument>()
    .Restore();
