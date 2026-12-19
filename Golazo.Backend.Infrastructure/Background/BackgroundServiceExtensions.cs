using Golazo.Backend.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Infrastructure.Background
{
    public static class BackgroundServiceExtensions
    {
        public static IServiceCollection AddBackgroundProcessing(this IServiceCollection services)
        {
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHostedService<WorkerService>();
            return services;
        }
    }
}
