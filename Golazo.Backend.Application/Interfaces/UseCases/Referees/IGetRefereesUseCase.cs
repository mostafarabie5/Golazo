using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Referees
{
    public interface IGetRefereesUseCase
    {
        Task<PaginatedResultDto<RefereeInfoDto>> ExecuteAsync(GetRefereeFilterDto filter);
    }
}
