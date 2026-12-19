using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Referees.GetRefereeById
{
    public interface IGetRefereeByIdUseCase
    {
        Task<RefereeInfoDto> ExecuteAsync(Guid refereeId);
    }
}
