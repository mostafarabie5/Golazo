namespace Golazo.Backend.Application.UseCases.Auth.ConfirmEmail
{
    public class ConfirmEmailDto
    {
        public string Email { get; set; } = null!;
        public string Otp { get; set; } = null!;
    }
}
