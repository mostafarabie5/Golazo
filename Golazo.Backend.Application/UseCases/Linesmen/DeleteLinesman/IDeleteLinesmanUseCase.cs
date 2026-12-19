using Golazo.Backend.Application.Dtos;

namespace Golazo.Backend.Application.UseCases.Linesmen.DeleteLinesman
{
    public interface IDeleteLinesmanUseCase
    {
        Task ExecuteAsync(Guid linesmanId);
    }
}
