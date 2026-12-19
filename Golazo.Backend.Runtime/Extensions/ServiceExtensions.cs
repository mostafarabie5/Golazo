using Asp.Versioning;
using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Infrastructure.Email;
using Golazo.Backend.Infrastructure.WebSockets;
using Golazo.Backend.Application.Exceptions;
using Golazo.Backend.Application.Services;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Golazo.Backend.Infrastructure.Settings;
using Golazo.Backend.Infrastructure.Persistence;
using Golazo.Backend.Infrastructure.Background;
using Golazo.Backend.Infrastructure.Persistence.Repositories;
using Golazo.Backend.Infrastructure.Persistence.Seeds;
using Golazo.Backend.Infrastructure.Identity;
using Golazo.Backend.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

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
        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IOtpIssuer, OtpIssuer>();
            services.AddSingleton<IFrontendSettings>(sp => sp.GetRequiredService<IOptions<FrontendSettings>>().Value);
            services.AddHostedService<WorkerService>();
            services.AddSingleton<GetMatchSeatsWebSocketHandler>();
            services.AddSingleton<IGetMatchSeatsWebSocketHandler>(sp => sp.GetRequiredService<GetMatchSeatsWebSocketHandler>());
            services.AddSingleton<ISeatBroadcaster>(sp => sp.GetRequiredService<GetMatchSeatsWebSocketHandler>());
        }
        public static void RegisterRepositories(this IServiceCollection services)
        {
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
        }
        public static void RegisterAuthentication(this IServiceCollection services, JwtSettings jwtSettings)
        {
            services.AddAuthentication(auth =>
            {
                auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),

                    ValidateIssuer = jwtSettings.ValidateIssuer,
                    ValidIssuer = jwtSettings.ValidIssuer,

                    ValidateAudience = jwtSettings.ValidateAudience,
                    ValidAudience = jwtSettings.ValidAudience,

                    ValidateLifetime = true,

                    RequireExpirationTime = jwtSettings.RequireExpirationTime,
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Cookies["AccessToken"];
                        if (!string.IsNullOrEmpty(token))
                        {
                            context.Token = token;
                        }
                        else if (context.Request.Headers.ContainsKey("Authorization"))
                        {
                            var authHeader = context.Request.Headers["Authorization"].ToString();
                            if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                            {
                                context.Token = authHeader.Substring("Bearer ".Length).Trim();
                            }
                        }
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers["Token-Expired"] = "true";
                        }
                        context.Response.Cookies.Delete("AccessToken");
                        context.NoResult();

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();
                        var userId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                        var tokenStamp = context.Principal?.FindFirstValue("SecurityStamp");

                        if (string.IsNullOrEmpty(userId))
                        {
                            context.Fail("Invalid token - missing user identification");
                            return;
                        }
                        var user = await userManager.FindByIdAsync(userId);

                        if (user == null || user.SecurityStamp != tokenStamp)
                        {
                            context.Fail("Token is no longer valid");
                        }
                    },
                };
            });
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
        public static void RegisterIdentity(this IServiceCollection services)
        {
            services.AddIdentity<AppUser, AppRole>(options =>
            {
                #region Configure Password
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;
                #endregion

                #region Configure Email
                options.User.RequireUniqueEmail = true;
                #endregion

                #region Configure SignIn
                options.SignIn.RequireConfirmedEmail = true;
                #endregion
            })
                .AddEntityFrameworkStores<ApplicationDbContext>();

        }
        public static void RegisterSeeder(this IServiceCollection services)
        {
            services.AddScoped<DatabaseSeeder>();
            services.AddScoped<RoleSeeder>();
            services.AddScoped<AdminSeeder>();
        }
    }
}
