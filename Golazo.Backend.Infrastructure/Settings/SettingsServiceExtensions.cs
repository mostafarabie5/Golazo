using Golazo.Backend.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Golazo.Backend.Infrastructure.Settings
{
    public static class SettingsServiceExtensions
    {
        public static IServiceCollection AddFrontendOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<FrontendOptions>()
                .Bind(configuration.GetSection(FrontendOptions.SectionName));

            services.AddSingleton<IFrontendSettings>(sp => sp.GetRequiredService<IOptions<FrontendOptions>>().Value);
            return services;
        }
    }
}
