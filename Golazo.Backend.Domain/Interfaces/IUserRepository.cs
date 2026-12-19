using Golazo.Backend.Domain.Entities;
using System.Linq.Expressions;

namespace Golazo.Backend.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task CreateNewUser(User user, string password);
        Task AddRolesAsync(User user, string role);
        Task AddRolesAsync(User user, List<string> roles);
        Task<User?> FindByEmailAsync(string email);
        Task<User?> FindByIdAsync(Guid userId);
        Task<User?> FindByNameAsync(string userName);
        Task<bool> CheckUserPassword(User user, string password);
        Task<List<string>> GetUserRole(User user);
        Task<List<User>> GetUserWithRole(string role);
        Task<bool> ExistsByEmailAsync(string email);

        Task<List<User>> GetAllAsync(
            Expression<Func<User, bool>>? predicate = null,
            bool tracking = false,
            int? page = null,
            int? count = null,
            Expression<Func<User, object>>? orderBy = null,
            bool descending = false);
        Task<int> GetCount(Expression<Func<User, bool>> predicate);
        Task DeleteAsync(Expression<Func<User, bool>> predicate);
        void Update(User user);
    }
}
