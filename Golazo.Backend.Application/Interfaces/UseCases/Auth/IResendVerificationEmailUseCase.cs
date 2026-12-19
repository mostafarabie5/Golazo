
namespace Golazo.Backend.Application.Interfaces.UseCases.Auth
{
    public interface IResendVerificationEmailUseCase
    {
        Task ExecuteAsync(string email);
    }
}
