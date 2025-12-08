using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface ITeamUseCase
    {
        Task<TeamInfoDto> CreateTeam(CreateTeamDto createTeamDto);
        Task<PaginatedResultDto<TeamInfoDto>> GetTeam(GetTeamFilterDto filter);
        Task<TeamInfoDto> GetTeam(Guid teamId);
        Task DeleteTeam(Guid teamId);
    }
}
