using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Referees
{
    public interface ICreateRefereeUseCase
    {
        Task<RefereeInfoDto> ExecuteAsync(CreateRefereeDto createRefereeDto);
    }
}
