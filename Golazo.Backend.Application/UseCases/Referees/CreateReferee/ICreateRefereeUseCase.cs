using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Referees.CreateReferee
{
    public interface ICreateRefereeUseCase
    {
        Task<RefereeInfoDto> ExecuteAsync(CreateRefereeDto createRefereeDto);
    }
}
