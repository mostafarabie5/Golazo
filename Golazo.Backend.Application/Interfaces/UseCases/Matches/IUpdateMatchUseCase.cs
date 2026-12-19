using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Matches
{
    public interface IUpdateMatchUseCase
    {
        Task<MatchInfoDto> ExecuteAsync(Guid matchId, CreateMatchDto createMatchDto);
    }
}
