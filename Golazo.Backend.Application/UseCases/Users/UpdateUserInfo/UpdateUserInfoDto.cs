using Golazo.Backend.Domain.Enums;

namespace Golazo.Backend.Application.UseCases.Users.UpdateUserInfo
{
    public class UpdateUserInfoDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string City { get; set; } = null!;
        public string? Address { get; set; }
    }
}
