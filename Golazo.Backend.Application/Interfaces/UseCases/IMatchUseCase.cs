using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IMatchUseCase
    {
        Task<MatchInfoDto> CreateMatch(CreateMatchDto createMatchDto);
        Task<MatchInfoDto> UpdateMatch(Guid matchId, CreateMatchDto createMatchDto);
        Task<PaginatedResultDto<MatchInfoDto>> GetMatch(GetMatchFilterDto filter);
        Task<MatchInfoDto> GetMatch(Guid matchId);
        Task DeleteMatch(Guid matchId);
    }
}
