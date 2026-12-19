using Golazo.Backend.Application.Dtos;
namespace Golazo.Backend.Application.Interfaces.UseCases.Stadiums
{
    public interface ICreateStadiumUseCase
    {
        Task<StadiumInfoDto> ExecuteAsync(CreateStadiumDto createStadiumDto);
    }
}
