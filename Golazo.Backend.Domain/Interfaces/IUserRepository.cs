using Golazo.Backend.Domain.Entities;

namespace Golazo.Backend.Domain.Interfaces
{
    public interface IUserRepository : IRepository<AppUser>
    {
        Task CreateNewUser(AppUser user, string password);
        Task AddRolesAsync(AppUser user, string role);
        Task AddRolesAsync(AppUser user, List<string> roles);
        Task<AppUser?> FindByEmailAsync(string email);
        Task<AppUser?> FindByIdAsync(Guid userId);
        Task<AppUser?> FindByNameAsync(string userName);
        Task<bool> CheckUserPassword(AppUser user, string password);
        Task<List<string>> GetUserRole(AppUser user);
        Task<List<AppUser>> GetUserWithRole(string role);
    }
}
