using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Referees
{
    public interface IGetRefereeByIdUseCase
    {
        Task<RefereeInfoDto> ExecuteAsync(Guid refereeId);
    }
}
