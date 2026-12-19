using Asp.Versioning;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Services;

namespace Golazo.Backend.Runtime.Extensions
{
    public static class ServiceExtensions
    {
        public static void RegisterUseCases(this IServiceCollection services)
        {
            var useCaseTypes = typeof(NotFoundException).Assembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false }
                    && t.Namespace!.StartsWith("Golazo.Backend.Application.UseCases")
                    && t.Name.EndsWith("UseCase"));

            foreach (var implementation in useCaseTypes)
            {
                var contract = implementation.GetInterface($"I{implementation.Name}")
                    ?? throw new InvalidOperationException($"{implementation.Name} must implement I{implementation.Name}.");
                services.AddScoped(contract, implementation);
            }
        }

        public static void RegisterApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IOtpIssuer, OtpIssuer>();
        }

        public static void RegisterApiVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
                .AddMvc()
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });
        }
    }
}
