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
    }
}

