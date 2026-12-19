using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Matches
{
    public interface IGetMatchByIdUseCase
    {
        Task<MatchInfoDto> ExecuteAsync(Guid matchId);
    }
}
