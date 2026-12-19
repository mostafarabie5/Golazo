using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Stadiums.GetStadiums
{
    public interface IGetStadiumsUseCase
    {
        Task<PaginatedResultDto<StadiumInfoDto>> ExecuteAsync(GetStadiumFilterDto filter);
    }
}
