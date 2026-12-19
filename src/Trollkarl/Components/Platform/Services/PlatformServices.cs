using Trollkarl.Components.Platform.Connectors;

namespace Trollkarl.Components.Platform.Services;

internal static class PlatformServices
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the services the Platform components use to work with the browser.
        /// </summary>
        public IServiceCollection AddPlatformServices()
            => services
                .AddSingleton<JsModuleFactory>()
                .AddSingleton<Tracker>()
                .AddSingleton<Clicks>()
                .AddSingleton<Overlays>()
                .AddSingleton<Busy>()
                .AddSingleton<Downloads>()
                .AddSingleton<FilePickers>()
                .AddSingleton<PrintDialogs>()
                .AddSingleton<LocalStorage>();
    }
}
