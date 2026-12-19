namespace Golazo.Backend.Application.Interfaces.UseCases.Reservations
{
    public interface ICancelReservationUseCase
    {
        Task ExecuteAsync(Guid userId, Guid id);
    }
}
