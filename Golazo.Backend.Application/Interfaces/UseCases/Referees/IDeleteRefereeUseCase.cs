using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Referees
{
    public interface IDeleteRefereeUseCase
    {
        Task ExecuteAsync(Guid refereeId);
    }
}
