using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Teams.DeleteTeam
{
    public interface IDeleteTeamUseCase
    {
        Task ExecuteAsync(Guid teamId);
    }
}
