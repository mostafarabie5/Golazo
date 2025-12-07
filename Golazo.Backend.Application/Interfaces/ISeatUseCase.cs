using Microsoft.AspNetCore.Http;

namespace Golazo.Backend.Application.Interfaces
{
    public interface ISeatUseCase
    {
        Task GetMatchSeatsWebSocketHandler(HttpContext context);
    }
}
