using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Teams
{
    public interface IGetTeamsUseCase
    {
        Task<PaginatedResultDto<TeamInfoDto>> ExecuteAsync(GetTeamFilterDto filter);
    }
}
