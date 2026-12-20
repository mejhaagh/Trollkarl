using System.Reactive.Concurrency;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Preferences;
using Trollkarl.Storage.Autosaves;

namespace Trollkarl.Storage;

internal static class PersistenceServices
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the values kept in the browser between sessions, each autosaved once it has stopped changing for a
        /// quiet time that suits how quickly it changes.
        /// </summary>
        public IServiceCollection AddPersistence()
            => services
                .AddPersistent<SaveWorkingCopy, WorkingCopy>(
                    WorkingCopy.Empty,
                    TimeSpan.FromSeconds(1))
                .AddPersistent<SavePrintoutOptions, PrintoutOptions>(
                    PrintoutOptions.Default,
                    TimeSpan.FromMilliseconds(100));

        private IServiceCollection AddPersistent<TStorage, T>(T fallback, TimeSpan quietTime)
            where TStorage : IAutosave<T>
            => services.AddSingleton(
                provider => new Persistent<T>(CreateAutosave<TStorage, T>(provider, quietTime),
                fallback));
    }

    extension(IServiceProvider services)
    {
        /// <summary>
        /// Replaces every persisted value with its autosaved one, once at startup, before the app runs.
        /// </summary>
        public async Task RestorePersistence()
        {
            await services.GetRequiredService<Persistent<WorkingCopy>>().Restore();
            await services.GetRequiredService<Persistent<PrintoutOptions>>().Restore();
        }
    }

    private static Throttled<T> CreateAutosave<TStorage, T>(IServiceProvider services, TimeSpan quietTime)
        where TStorage : IAutosave<T>
    {
        var storage = ActivatorUtilities.CreateInstance<TStorage>(services);
        var busy = services.GetRequiredService<Busy>();
        var asBusy = new ShownAsBusy<T>(storage, busy);
        var failsafe = new Failsafe<T>(asBusy);
        return new Throttled<T>(failsafe, quietTime, DefaultScheduler.Instance);
    }
}
