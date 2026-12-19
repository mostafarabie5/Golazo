using Golazo.Backend.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Golazo.Backend.Infrastructure.WebSockets
{
    public static class WebSocketServiceExtensions
    {
        public static IServiceCollection AddSeatWebSockets(this IServiceCollection services)
        {
            services.AddSingleton<GetMatchSeatsWebSocketHandler>();
            services.AddSingleton<IGetMatchSeatsWebSocketHandler>(sp => sp.GetRequiredService<GetMatchSeatsWebSocketHandler>());
            services.AddSingleton<ISeatBroadcaster>(sp => sp.GetRequiredService<GetMatchSeatsWebSocketHandler>());
            return services;
        }
    }
}
