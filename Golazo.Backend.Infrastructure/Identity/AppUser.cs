using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Golazo.Backend.Infrastructure.Identity
{
    public class AppUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public Gender Gender { get; set; }
        public string City { get; set; } = null!;
        public string? Address { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedOn { get; set; } = DateTimeOffset.UtcNow;
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Otp> Otps { get; set; } = new List<Otp>();
    }
}
