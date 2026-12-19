using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Teams
{
    public interface ICreateTeamUseCase
    {
        Task<TeamInfoDto> ExecuteAsync(CreateTeamDto createTeamDto);
    }
}
