using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Matches.GetMatchById
{
    public interface IGetMatchByIdUseCase
    {
        Task<MatchInfoDto> ExecuteAsync(Guid matchId);
    }
}
