using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Trollkarl;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddPlatformServices();
builder.Services.AddSingleton<IDocumentSerializer, DocumentSerializer>();

await builder.Build().RunAsync();
