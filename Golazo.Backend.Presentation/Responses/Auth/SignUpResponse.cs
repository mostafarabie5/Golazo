using Golazo.Backend.Domain.Enums;

namespace Golazo.Backend.Presentation.Responses.Auth
{
    public class SignUpResponse
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string City { get; set; } = null!;
        public string? Address { get; set; }
    }
}
