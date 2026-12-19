namespace Golazo.Backend.Application.UseCases.Matches.DeleteMatch
{
    public interface IDeleteMatchUseCase
    {
        Task ExecuteAsync(Guid matchId);
    }
}
