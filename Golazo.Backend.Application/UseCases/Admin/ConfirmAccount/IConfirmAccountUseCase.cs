
namespace Golazo.Backend.Application.UseCases.Admin.ConfirmAccount
{
    public interface IConfirmAccountUseCase
    {
        Task ExecuteAsync(Guid userId);
    }
}
