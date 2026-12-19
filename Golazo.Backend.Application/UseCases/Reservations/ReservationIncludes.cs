using Golazo.Backend.Domain.Entities;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Reservations
{
    internal static class ReservationIncludes
    {
        public static Expression<Func<Reservation, object>>[] Full() =>
        [
            r => r.Seat,
            r => r.Match,
            r => r.Match.HomeTeam,
            r => r.Match.AwayTeam,
            r => r.Match.Stadium,
            r => r.Match.Referee,
            r => r.Match.Linesman1,
            r => r.Match.Linesman2
        ];
    }
}
