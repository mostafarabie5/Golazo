namespace Golazo.Backend.Application.UseCases.Referees.CreateReferee
{
    public class CreateRefereeDto
    {
        public string Name { get; set; } = null!;
        public bool IsInternational { get; set; }
    }
}
