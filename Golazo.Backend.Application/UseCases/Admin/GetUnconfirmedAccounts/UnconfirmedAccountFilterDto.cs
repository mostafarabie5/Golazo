using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Enums.Sorting;

namespace Golazo.Backend.Application.UseCases.Admin.GetUnconfirmedAccounts
{
    public class UnconfirmedAccountFilterDto
    {
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public Gender? Gender { get; set; }
        public string? City { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Address { get; set; }
        public UserRoles? Role { get; set; }
        public UnconfirmedOrderBy? OrderBy { get; set; }
        public bool IsDescending = true;
        public int Page { get; set; } = 1;
        public int Count { get; set; } = 10;
    }
}
