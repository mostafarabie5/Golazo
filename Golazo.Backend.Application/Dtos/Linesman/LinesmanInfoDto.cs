namespace Golazo.Backend.Application.Dtos
{
    public class LinesmanInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsInternational { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedOn { get; set; }
    }
}
