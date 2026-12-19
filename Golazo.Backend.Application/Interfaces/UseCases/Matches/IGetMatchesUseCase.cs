using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Matches
{
    public interface IGetMatchesUseCase
    {
        Task<PaginatedResultDto<MatchInfoDto>> ExecuteAsync(GetMatchFilterDto filter);
    }
}
