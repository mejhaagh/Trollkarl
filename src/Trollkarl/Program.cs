using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Trollkarl;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddPlatformServices();
builder.Services.AddSingleton<IDocumentSerializer, DocumentSerializer>();
builder.Services.AddSingleton<IAutosave, Autosave>();

await builder.Build().RunAsync();
