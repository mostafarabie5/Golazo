
namespace Golazo.Backend.Application.Interfaces.UseCases.Admin
{
    public interface IDeleteUserUseCase
    {
        Task ExecuteAsync(Guid userId);
    }
}
