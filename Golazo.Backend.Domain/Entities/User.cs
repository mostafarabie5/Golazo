using Golazo.Backend.Domain.Enums;

namespace Golazo.Backend.Domain.Entities
{
    /// <summary>
    /// Framework-free user model. Persistence/identity concerns live in Infrastructure (AppUser).
    /// </summary>
    public class User
    {
        public Guid Id { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string City { get; set; } = null!;
        public string? Address { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedOn { get; set; } = DateTimeOffset.UtcNow;
    }
}
