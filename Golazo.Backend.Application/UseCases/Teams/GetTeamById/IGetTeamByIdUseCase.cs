using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Teams.GetTeamById
{
    public interface IGetTeamByIdUseCase
    {
        Task<TeamInfoDto> ExecuteAsync(Guid teamId);
    }
}
