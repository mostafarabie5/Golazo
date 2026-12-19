namespace Golazo.Backend.Domain.Common
{
    public interface IAuditable
    {
        DateTimeOffset CreatedAt { get; set; }
        DateTimeOffset UpdatedOn { get; set; }
    }
}
