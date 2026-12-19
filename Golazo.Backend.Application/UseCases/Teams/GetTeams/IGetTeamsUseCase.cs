using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Teams.GetTeams
{
    public interface IGetTeamsUseCase
    {
        Task<PaginatedResultDto<TeamInfoDto>> ExecuteAsync(GetTeamFilterDto filter);
    }
}
