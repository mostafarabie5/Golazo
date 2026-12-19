
namespace Golazo.Backend.Application.UseCases.Auth.ResendVerificationEmail
{
    public interface IResendVerificationEmailUseCase
    {
        Task ExecuteAsync(string email);
    }
}
