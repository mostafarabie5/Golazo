using Golazo.Backend.Application.Dtos;
using Golazo.Backend.Application.Dtos.Stadium;

namespace Golazo.Backend.Application.Interfaces.UseCases.Stadiums
{
    public interface IGetStadiumsUseCase
    {
        Task<PaginatedResultDto<StadiumInfoDto>> ExecuteAsync(GetStadiumFilterDto filter);
    }
}
