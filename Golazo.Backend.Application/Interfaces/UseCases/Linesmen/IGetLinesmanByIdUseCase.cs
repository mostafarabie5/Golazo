using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Linesmen
{
    public interface IGetLinesmanByIdUseCase
    {
        Task<LinesmanInfoDto> ExecuteAsync(Guid linesmanId);
    }
}
