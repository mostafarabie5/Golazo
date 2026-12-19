using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Reservations.GetReservations
{
    public interface IGetReservationsUseCase
    {
        Task<PaginatedResultDto<ReservationInfoDto>> ExecuteAsync(Guid userId, ReservationFilterDto filter);
    }
}
