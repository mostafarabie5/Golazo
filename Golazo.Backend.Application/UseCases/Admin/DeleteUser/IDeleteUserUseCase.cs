
namespace Golazo.Backend.Application.UseCases.Admin.DeleteUser
{
    public interface IDeleteUserUseCase
    {
        Task ExecuteAsync(Guid userId);
    }
}
