using Golazo.Backend.Domain.Entities;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateAuthToken(User user);
        string GenerateOtpToken(string email, string otp);
        string GeneratePasswordResetToken(string email);
        T ValidateToken<T>(string token);
    }
}
