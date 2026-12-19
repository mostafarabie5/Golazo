using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Teams
{
    public interface IDeleteTeamUseCase
    {
        Task ExecuteAsync(Guid teamId);
    }
}
