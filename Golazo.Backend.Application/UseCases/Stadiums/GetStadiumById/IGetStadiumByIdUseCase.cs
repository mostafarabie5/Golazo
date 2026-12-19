using Golazo.Backend.Application.Dtos;
namespace Golazo.Backend.Application.UseCases.Stadiums.GetStadiumById
{
    public interface IGetStadiumByIdUseCase
    {
        Task<StadiumInfoDto> ExecuteAsync(Guid stadiumId);
    }
}
