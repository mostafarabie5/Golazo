using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Referees.GetReferees
{
    public interface IGetRefereesUseCase
    {
        Task<PaginatedResultDto<RefereeInfoDto>> ExecuteAsync(GetRefereeFilterDto filter);
    }
}
