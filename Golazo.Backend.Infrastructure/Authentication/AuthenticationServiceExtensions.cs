using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Golazo.Backend.Infrastructure.Authentication
{
    public static class AuthenticationServiceExtensions
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<JwtOptions>()
                .Bind(configuration.GetSection(JwtOptions.SectionName))
                .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.SecretKey), $"{JwtOptions.SectionName}:{nameof(JwtOptions.SecretKey)} is missing.")
                .ValidateOnStart();

            services.AddScoped<IJwtService, JwtService>();

            services.AddAuthentication(auth =>
            {
                auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                auth.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options => options.Events = CreateEvents());

            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
                {
                    var jwt = jwtOptions.Value;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),

                        ValidateIssuer = jwt.ValidateIssuer,
                        ValidIssuer = jwt.ValidIssuer,

                        ValidateAudience = jwt.ValidateAudience,
                        ValidAudience = jwt.ValidAudience,

                        ValidateLifetime = true,

                        RequireExpirationTime = jwt.RequireExpirationTime,
                    };
                });

            return services;
        }

        private static JwtBearerEvents CreateEvents() => new()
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
    }
}
