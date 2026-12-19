namespace Golazo.Backend.Application.UseCases.Reservations.CancelReservation
{
    public interface ICancelReservationUseCase
    {
        Task ExecuteAsync(Guid userId, Guid id);
    }
}
