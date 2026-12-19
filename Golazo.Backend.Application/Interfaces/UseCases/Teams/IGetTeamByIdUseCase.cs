using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Teams
{
    public interface IGetTeamByIdUseCase
    {
        Task<TeamInfoDto> ExecuteAsync(Guid teamId);
    }
}
