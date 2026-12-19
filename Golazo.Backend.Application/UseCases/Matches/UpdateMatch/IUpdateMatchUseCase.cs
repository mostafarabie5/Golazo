using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Matches.UpdateMatch
{
    public interface IUpdateMatchUseCase
    {
        Task<MatchInfoDto> ExecuteAsync(Guid matchId, CreateMatchDto createMatchDto);
    }
}
