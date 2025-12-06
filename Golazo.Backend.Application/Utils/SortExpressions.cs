using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums.Sorting;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.Utils
{
    public static class SortExpressions
    {
        public static Expression<Func<AppUser, object>> OrderUnconfirmedAccount(UnconfirmedOrderBy? orderBy)
        {
            return orderBy switch
            {
                UnconfirmedOrderBy.FirstName => u => u.FirstName,
                UnconfirmedOrderBy.LastName => u => u.LastName,
                UnconfirmedOrderBy.Email => u => u.Email!,
                UnconfirmedOrderBy.City => u => u.City,
                UnconfirmedOrderBy.Address => u => u.Address!,
                UnconfirmedOrderBy.BirthDate => u => u.BirthDate,
                UnconfirmedOrderBy.CreatedAt => u => u.CreatedAt,
                _ => u => u.CreatedAt,
            };
        }
        public static Expression<Func<Referee, object>> OrderReferees(RefereeOrderBy? orderBy)
        {
            return orderBy switch
            {
                RefereeOrderBy.Name => r => r.Name,
                RefereeOrderBy.International => r => r.IsInternational,
                RefereeOrderBy.CreatedAt => r => r.CreatedAt,
                _ => r => r.Name
            };
        }
        public static Expression<Func<Linesman, object>> OrderLinesman(LinesmanOrderBy? orderBy)
        {
            return orderBy switch
            {
                LinesmanOrderBy.Name => r => r.Name,
                LinesmanOrderBy.International => r => r.IsInternational,
                LinesmanOrderBy.CreatedAt => r => r.CreatedAt,
                _ => r => r.Name
            };
        }
        public static Expression<Func<Stadium, object>> OrderStadium(StadiumOrderBy? orderBy)
        {
            return orderBy switch
            {
                StadiumOrderBy.Name => r => r.Name,
                StadiumOrderBy.CreatedAt => r => r.CreatedAt,
                _ => r => r.Name
            };
        }
        public static Expression<Func<Team, object>> OrderTeam(TeamOrderBy? orderBy)
        {
            return orderBy switch
            {
                TeamOrderBy.Name => t => t.Name,
                TeamOrderBy.Stadium => t => t.Stadium.Name,
                TeamOrderBy.CreatedAt => t => t.CreatedAt,
                _ => t => t.Name
            };
        }
    }
}

