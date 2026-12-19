using Microsoft.AspNetCore.Http;

namespace Golazo.Backend.Infrastructure.WebSockets
{
    public interface IGetMatchSeatsWebSocketHandler
    {
        Task HandleAsync(HttpContext context);
    }
}
