using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Referees.DeleteReferee
{
    public interface IDeleteRefereeUseCase
    {
        Task ExecuteAsync(Guid refereeId);
    }
}
