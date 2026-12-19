using Golazo.Backend.Domain.Interfaces;
using Golazo.Backend.Infrastructure.Persistence.Options;
using Golazo.Backend.Infrastructure.Persistence.Repositories;
using Golazo.Backend.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Golazo.Backend.Infrastructure.Persistence
{
    public static class PersistenceServiceExtensions
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<PostgresOptions>()
                .Bind(configuration.GetSection(PostgresOptions.SectionName))
                .Validate(postgres => !string.IsNullOrWhiteSpace(postgres.Host) && !string.IsNullOrWhiteSpace(postgres.DB),
                    $"{PostgresOptions.SectionName} settings are missing.")
                .ValidateOnStart();

            services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
            {
                var postgres = serviceProvider.GetRequiredService<IOptions<PostgresOptions>>().Value;
                var connectionString = $"Host={postgres.Host};Port={postgres.Port};Database={postgres.DB};Username={postgres.User};Password={postgres.Password}";

                options.UseNpgsql(connectionString, npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(5);
                    npgsqlOptions.CommandTimeout(180);
                });
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOtpRepository, OtpRepository>();
            services.AddScoped<IRefereeRepository, RefereeRepository>();
            services.AddScoped<ILinesmanRepository, LinesmanRepository>();
            services.AddScoped<IStadiumRepository, StadiumRepository>();
            services.AddScoped<ISeatRepository, SeatRepository>();
            services.AddScoped<ITeamRepository, TeamRepository>();
            services.AddScoped<IMatchRepository, MatchRepository>();
            services.AddScoped<IReservationRepository, ReservationRepository>();

            services.AddScoped<DatabaseSeeder>();
            services.AddScoped<RoleSeeder>();
            services.AddScoped<AdminSeeder>();

            return services;
        }
    }
}
