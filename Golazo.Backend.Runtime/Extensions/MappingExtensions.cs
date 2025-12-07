using Golazo.Backend.Runtime.Mapping;

namespace Golazo.Backend.Runtime.Extensions
{
    public static class MappingExtensions
    {
        public static void RegisterMappingProfiles(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<AppUserMapping>();
                cfg.AddProfile<AdminMapping>();
                cfg.AddProfile<RefereeMapping>();
                cfg.AddProfile<LinesmanMapping>();
                cfg.AddProfile<StadiumMapping>();
                cfg.AddProfile<SeatMapping>();
                cfg.AddProfile<UserMapping>();
                cfg.AddProfile<TeamMapping>();
                cfg.AddProfile<MatchMapping>();
                cfg.AddProfile<ReservationMapping>();
            });
        }
    }
}
