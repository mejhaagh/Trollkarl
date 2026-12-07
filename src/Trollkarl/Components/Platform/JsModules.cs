using Microsoft.JSInterop;

namespace Trollkarl.Components.Platform;

internal static class JsModules
{
    extension(IJSRuntime jsRuntime)
    {
        /// <summary>
        /// Loads the JavaScript module at a path relative to the app's base URL. A failure is logged before it is
        /// rethrown, because the returned task is often only awaited much later, in a place that may swallow it.
        /// </summary>
        public async Task<IJSObjectReference> ImportModule(string modulePath, ILogger logger)
        {
            try
            {
                return await jsRuntime.InvokeAsync<IJSObjectReference>("import", modulePath);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to import JavaScript module {ModulePath}", modulePath);
                throw;
            }
        }
    }
}
