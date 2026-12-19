using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Application.Interfaces.UseCases.Reservations;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Reservations
{
    public class CancelReservationUseCase : ICancelReservationUseCase
    {
        private readonly ISeatBroadcaster _seatBroadcaster;
        private readonly IReservationRepository _reservationRepository;

        public CancelReservationUseCase(ISeatBroadcaster seatBroadcaster, IReservationRepository reservationRepository)
        {
            _seatBroadcaster = seatBroadcaster;
            _reservationRepository = reservationRepository;
        }

        public async Task ExecuteAsync(Guid userId, Guid id)
        {
            Expression<Func<Reservation, bool>> predicate = r => r.Id == id;

            var reservation = await _reservationRepository.FindOneAsync(
                predicate: predicate,
                includes: r => r.Match) ?? throw new BadHttpRequestException("You do not have a reservation for this match.");

            if (reservation.UserId != userId)
                throw new UnauthorizedAccessException();

            if (DateTimeOffset.UtcNow.AddDays(3) > reservation.Match.ScheduledDateTime)
                throw new BadHttpRequestException("Reservations cannot be canceled within 3 days of the match.");

            await _reservationRepository.DeleteAsync(predicate);
            await _seatBroadcaster.BroadcastSeatsAsync(reservation.MatchId);
        }
    }
}
