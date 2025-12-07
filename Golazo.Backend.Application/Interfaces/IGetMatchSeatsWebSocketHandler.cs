using Microsoft.AspNetCore.Http;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IGetMatchSeatsWebSocketHandler
    {
        Task HandleAsync(HttpContext context);
    }
}
