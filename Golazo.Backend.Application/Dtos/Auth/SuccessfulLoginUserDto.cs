using Golazo.Backend.Domain.Enums;

namespace Golazo.Backend.Application.Dtos
{
    public class SuccessfulLoginUserDto
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public string City { get; set; } = null!;
        public string? Address { get; set; }
        public Gender Gender { get; set; }
        public List<UserRoles> Roles { get; set; } = new List<UserRoles>();
        public string? Token { get; set; }
        public bool EmailConfirmed { get; set; }
    }
}
