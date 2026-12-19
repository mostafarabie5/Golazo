using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Application
{
    public static class DependencyInjection
    {
        private const string UseCasesNamespace = "Golazo.Backend.Application.UseCases";

        /// <summary>
        /// Registers the Application layer: every use case (found by assembly scan; the class name must
        /// end in <c>UseCase</c> and implement <c>I&lt;ClassName&gt;</c>) plus shared helpers.
        /// </summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddUseCases();
            services.AddScoped<IOtpIssuer, OtpIssuer>();
            return services;
        }

        private static IServiceCollection AddUseCases(this IServiceCollection services)
        {
            var useCaseTypes = typeof(DependencyInjection).Assembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false }
                    && t.Namespace!.StartsWith(UseCasesNamespace)
                    && t.Name.EndsWith("UseCase"));

            foreach (var implementation in useCaseTypes)
            {
                var contract = implementation.GetInterface($"I{implementation.Name}")
                    ?? throw new InvalidOperationException($"{implementation.Name} must implement I{implementation.Name}.");
                services.AddScoped(contract, implementation);
            }

            return services;
        }
    }
}
