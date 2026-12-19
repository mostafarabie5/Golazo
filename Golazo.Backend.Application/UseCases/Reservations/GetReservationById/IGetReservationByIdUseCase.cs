using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Reservations.GetReservationById
{
    public interface IGetReservationByIdUseCase
    {
        Task<ReservationInfoDto> ExecuteAsync(Guid userId, Guid reservationId);
    }
}
