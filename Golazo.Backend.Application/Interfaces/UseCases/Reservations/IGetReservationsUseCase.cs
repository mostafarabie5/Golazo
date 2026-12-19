using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.Interfaces.UseCases.Reservations
{
    public interface IGetReservationsUseCase
    {
        Task<PaginatedResultDto<ReservationInfoDto>> ExecuteAsync(Guid userId, ReservationFilterDto filter);
    }
}
