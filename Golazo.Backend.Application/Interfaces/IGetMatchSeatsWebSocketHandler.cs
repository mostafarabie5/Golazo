using Microsoft.AspNetCore.Http;
using System.Net.WebSockets;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IGetMatchSeatsWebSocketHandler
    {
        Task HandleAsync(HttpContext context);
        Task BroadcastSeatsAsync(Guid matchId, IServiceProvider serviceProvider);
    }
}
