using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Matches.GetMatches
{
    public interface IGetMatchesUseCase
    {
        Task<PaginatedResultDto<MatchInfoDto>> ExecuteAsync(GetMatchFilterDto filter);
    }
}
