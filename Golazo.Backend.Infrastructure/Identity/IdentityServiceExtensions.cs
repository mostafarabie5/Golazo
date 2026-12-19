using Golazo.Backend.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Infrastructure.Identity
{
    public static class IdentityServiceExtensions
    {
        public static IServiceCollection AddAppIdentity(this IServiceCollection services)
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

            return services;
        }
    }
}
