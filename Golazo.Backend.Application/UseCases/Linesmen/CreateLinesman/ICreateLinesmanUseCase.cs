using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Linesmen.CreateLinesman
{
    public interface ICreateLinesmanUseCase
    {
        Task<LinesmanInfoDto> ExecuteAsync(CreateLinesmanDto createLinesmanDto);
    }
}
