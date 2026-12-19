using Golazo.Backend.Infrastructure.Authentication;
using Golazo.Backend.Infrastructure.Background;
using Golazo.Backend.Infrastructure.Email;
using Golazo.Backend.Infrastructure.Identity;
using Golazo.Backend.Infrastructure.Persistence;
using Golazo.Backend.Infrastructure.Settings;
using Golazo.Backend.Infrastructure.WebSockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Infrastructure
{
    public static class DependencyInjection
    {
        /// <summary>Registers every Infrastructure service; each feature folder owns its own registration.</summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
            services
                .AddFrontendOptions(configuration)
                .AddPersistence(configuration)
                .AddAppIdentity()
                .AddJwtAuthentication(configuration)
                .AddEmail()
                .AddSeatWebSockets()
                .AddBackgroundProcessing();
    }
}
