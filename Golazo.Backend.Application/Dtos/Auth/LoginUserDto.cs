namespace Golazo.Backend.Application.Dtos
{
    public class LoginUserDto
    {
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string Password { get; set; } = null!;
    }
}
