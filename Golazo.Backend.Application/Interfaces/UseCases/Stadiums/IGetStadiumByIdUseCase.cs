using Golazo.Backend.Application.Dtos;
namespace Golazo.Backend.Application.Interfaces.UseCases.Stadiums
{
    public interface IGetStadiumByIdUseCase
    {
        Task<StadiumInfoDto> ExecuteAsync(Guid stadiumId);
    }
}
