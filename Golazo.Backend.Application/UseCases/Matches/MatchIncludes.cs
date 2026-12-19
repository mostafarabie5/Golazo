using Golazo.Backend.Domain.Entities;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.UseCases.Matches
{
    internal static class MatchIncludes
    {
        public static Expression<Func<Match, object>>[] Full() =>
        [
            m => m.HomeTeam,
            m => m.HomeTeam.Stadium,
            m => m.AwayTeam,
            m => m.AwayTeam.Stadium,
            m => m.Stadium,
            m => m.Referee,
            m => m.Linesman1,
            m => m.Linesman2
        ];
    }
}
