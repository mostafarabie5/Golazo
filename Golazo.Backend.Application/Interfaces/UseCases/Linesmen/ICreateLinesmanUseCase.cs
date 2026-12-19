using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Linesmen
{
    public interface ICreateLinesmanUseCase
    {
        Task<LinesmanInfoDto> ExecuteAsync(CreateLinesmanDto createLinesmanDto);
    }
}
