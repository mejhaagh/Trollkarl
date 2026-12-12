using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Trollkarl;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Connectors = Trollkarl.Components.Platform.Connectors;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddSingleton<JsModuleFactory>();
builder.Services.AddSingleton<Connectors.Tracker>();
builder.Services.AddSingleton<Clicks>();
builder.Services.AddSingleton<Overlays>();
builder.Services.AddSingleton<Downloads>();
builder.Services.AddSingleton<IDocumentSerializer, DocumentSerializer>();

await builder.Build().RunAsync();
