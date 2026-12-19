using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Teams.CreateTeam
{
    public interface ICreateTeamUseCase
    {
        Task<TeamInfoDto> ExecuteAsync(CreateTeamDto createTeamDto);
    }
}
