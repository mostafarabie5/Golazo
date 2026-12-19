using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Reservations
{
    public interface ICreateReservationUseCase
    {
        Task<ReservationInfoDto> ExecuteAsync(CreateReservationDto createReservationDto);
    }
}
