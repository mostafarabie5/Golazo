namespace Golazo.Backend.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        public Task SaveChangesAsync();
    }
}
