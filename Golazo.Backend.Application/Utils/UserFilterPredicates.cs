using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using System.Linq.Expressions;

namespace Golazo.Backend.Application.Utils
{
    public static class UserFilterPredicates
    {
        public static Expression<Func<User, bool>> Build(
            string? email,
            string? userName,
            string? firstName,
            string? lastName,
            Gender? gender,
            string? city,
            DateOnly? birthDate,
            string? address,
            List<Guid> userIds,
            bool onlyUnconfirmed)
        {
            return u => (string.IsNullOrEmpty(email) || u.Email!.Contains(email)) &&
                (string.IsNullOrEmpty(userName) || (u.UserName != null && u.UserName!.Contains(userName))) &&
                (string.IsNullOrEmpty(firstName) || u.FirstName.Contains(firstName)) &&
                (string.IsNullOrEmpty(lastName) || u.LastName.Contains(lastName)) &&
                (gender == null || gender == u.Gender) &&
                (string.IsNullOrEmpty(city) || (u.City.Contains(city))) &&
                (birthDate == null || u.BirthDate.Equals(birthDate)) &&
                (string.IsNullOrEmpty(address) || (u.Address != null && u.Address.Contains(address))) &&
                (!userIds.Any() || userIds.Contains(u.Id)) &&
                (!onlyUnconfirmed || u.EmailConfirmed == false);
        }
    }
}
