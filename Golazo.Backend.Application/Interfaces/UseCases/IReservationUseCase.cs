using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IReservationUseCase
    {
        Task<ReservationInfoDto> CreateNewReservaion(CreateReservationDto createReservationDto);
        Task CancelReservation(Guid userId, Guid id);
    }
}
