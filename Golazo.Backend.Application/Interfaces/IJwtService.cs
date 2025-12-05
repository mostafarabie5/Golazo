using Golazo.Backend.Domain.Entities;

namespace Golazo.Backend.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateAuthToken(AppUser user);
        string GenerateOtpToken(string email, string otp);
        string GeneratePasswordResetToken(string email);
        T ValidateToken<T>(string token);
    }
}
