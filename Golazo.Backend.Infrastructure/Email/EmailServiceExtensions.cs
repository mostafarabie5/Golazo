using Golazo.Backend.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Infrastructure.Email
{
    public static class EmailServiceExtensions
    {
        public static IServiceCollection AddEmail(this IServiceCollection services)
        {
            services.AddScoped<IEmailService, EmailService>();
            return services;
        }
    }
}
