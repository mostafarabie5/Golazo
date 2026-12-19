using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Reservations.CreateReservation
{
    public interface ICreateReservationUseCase
    {
        Task<ReservationInfoDto> ExecuteAsync(CreateReservationDto createReservationDto);
    }
}
