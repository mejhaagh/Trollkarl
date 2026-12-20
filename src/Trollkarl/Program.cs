using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Reactive.Concurrency;
using Trollkarl;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Preferences;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddPlatformServices();
builder.Services.AddSingleton<IScheduler>(DefaultScheduler.Instance);
builder.Services.AddSingleton<IDocumentSerializer, DocumentSerializer>();
builder.Services.AddSingleton<SaveWorkingCopy>();
builder.Services.AddSingleton<SavePrintoutOptions>();
builder.Services.AddSingleton<IAutosave<WorkingCopy>>(services =>
    ConfigureAutosave<SaveWorkingCopy, WorkingCopy>(services, TimeSpan.FromSeconds(1)));
builder.Services.AddSingleton<IAutosave<PrintoutOptions>>(services =>
    ConfigureAutosave<SavePrintoutOptions, PrintoutOptions>(services, TimeSpan.FromMilliseconds(100)));
builder.Services.AddSingleton(services => new Persistent<WorkingCopy>(
    services.GetRequiredService<IAutosave<WorkingCopy>>(),
    WorkingCopy.Empty));
builder.Services.AddSingleton(services => new Persistent<PrintoutOptions>(
    services.GetRequiredService<IAutosave<PrintoutOptions>>(),
    PrintoutOptions.Default));

var host = builder.Build();
await Restore(host.Services);
await host.RunAsync();

static Throttled<T> ConfigureAutosave<TStorage, T>(IServiceProvider services, TimeSpan quietTime)
    where TStorage : IAutosave<T>
{
    var scheduler = services.GetRequiredService<IScheduler>();
    var storage = services.GetRequiredService<TStorage>();
    var busy = services.GetRequiredService<Busy>();
    var asBusy = new ShownAsBusy<T>(storage, busy);
    var failsafe = new Failsafe<T>(asBusy);
    var throttled = new Throttled<T>(failsafe, quietTime, scheduler);
    return throttled;
}

static async Task Restore(IServiceProvider services)
{
    await services.GetRequiredService<Persistent<WorkingCopy>>().Restore();
    await services.GetRequiredService<Persistent<PrintoutOptions>>().Restore();
}
