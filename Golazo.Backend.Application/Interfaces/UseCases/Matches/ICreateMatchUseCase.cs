using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Matches
{
    public interface ICreateMatchUseCase
    {
        Task<MatchInfoDto> ExecuteAsync(CreateMatchDto createMatchDto);
    }
}
