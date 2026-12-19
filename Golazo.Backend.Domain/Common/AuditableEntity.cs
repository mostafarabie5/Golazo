namespace Golazo.Backend.Domain.Common
{
    public abstract class AuditableEntity : BaseEntity, IAuditable
    {
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedOn { get; set; } = DateTimeOffset.UtcNow;
    }
}
