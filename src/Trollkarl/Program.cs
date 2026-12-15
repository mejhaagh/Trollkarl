using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Reactive.Concurrency;
using Trollkarl;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddPlatformServices();
builder.Services.AddSingleton<IDocumentSerializer, DocumentSerializer>();
builder.Services.AddSingleton<Autosave>();
builder.Services.AddSingleton<IAutosave>(services =>
    new Throttled(
        services.GetRequiredService<Autosave>(),
        TimeSpan.FromMilliseconds(500), DefaultScheduler.Instance));

await builder.Build().RunAsync();
