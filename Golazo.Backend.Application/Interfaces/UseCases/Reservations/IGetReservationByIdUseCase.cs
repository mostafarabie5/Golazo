using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Reservations
{
    public interface IGetReservationByIdUseCase
    {
        Task<ReservationInfoDto> ExecuteAsync(Guid userId, Guid reservationId);
    }
}
