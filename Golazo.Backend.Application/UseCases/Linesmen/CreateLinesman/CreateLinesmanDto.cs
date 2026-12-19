namespace Golazo.Backend.Application.UseCases.Linesmen.CreateLinesman
{
    public class CreateLinesmanDto
    {
        public string Name { get; set; } = null!;
        public bool IsInternational { get; set; }
    }
}
