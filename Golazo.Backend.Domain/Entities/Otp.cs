using Golazo.Backend.Domain.Common;
using Golazo.Backend.Domain.Enums;

namespace Golazo.Backend.Domain.Entities
{
    public class Otp : AuditableEntity
    {
        public string Code { get; set; } = null!;
        public DateTimeOffset ExpireAt { get; set; }
        public OtpType Type { get; set; }
        public bool IsValid { get; set; } = true;
        public Guid UserId { get; set; }
    }
}

