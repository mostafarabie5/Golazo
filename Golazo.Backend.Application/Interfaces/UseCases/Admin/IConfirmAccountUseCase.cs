
namespace Golazo.Backend.Application.Interfaces.UseCases.Admin
{
    public interface IConfirmAccountUseCase
    {
        Task ExecuteAsync(Guid userId);
    }
}
