using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Matches.CreateMatch
{
    public interface ICreateMatchUseCase
    {
        Task<MatchInfoDto> ExecuteAsync(CreateMatchDto createMatchDto);
    }
}
