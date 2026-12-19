using Golazo.Backend.Application.Dtos;
namespace Golazo.Backend.Application.UseCases.Stadiums.CreateStadium
{
    public interface ICreateStadiumUseCase
    {
        Task<StadiumInfoDto> ExecuteAsync(CreateStadiumDto createStadiumDto);
    }
}
