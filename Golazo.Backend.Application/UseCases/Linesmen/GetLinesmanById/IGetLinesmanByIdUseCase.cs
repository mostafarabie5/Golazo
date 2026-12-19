using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Linesmen.GetLinesmanById
{
    public interface IGetLinesmanByIdUseCase
    {
        Task<LinesmanInfoDto> ExecuteAsync(Guid linesmanId);
    }
}
