namespace Golazo.Backend.Application.Dtos
{
    public class ConfirmEmailDto
    {
        public string Email { get; set; } = null!;
        public string Otp { get; set; } = null!;
    }
}
