using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Golazo.Backend.Infrastructure.Identity;
using Golazo.Backend.Infrastructure.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Golazo.Backend.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public UserRepository(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task CreateNewUser(User user, string password)
        {
            var appUser = ToAppUser(user);
            await _userManager.CreateAsync(appUser, password);
            user.Id = appUser.Id;
        }
        public async Task AddRolesAsync(User user, string role)
        {
            var appUser = await GetAppUser(user.Id);
            await _userManager.AddToRoleAsync(appUser, role);
        }
        public async Task AddRolesAsync(User user, List<string> roles)
        {
            var appUser = await GetAppUser(user.Id);
            await _userManager.AddToRolesAsync(appUser, roles);
        }
        public async Task<User?> FindByEmailAsync(string email)
            => ToDomain(await _userManager.FindByEmailAsync(email));
        public async Task<User?> FindByIdAsync(Guid userId)
            => ToDomain(await _userManager.FindByIdAsync(userId.ToString()));
        public async Task<User?> FindByNameAsync(string userName)
            => ToDomain(await _userManager.FindByNameAsync(userName));
        public async Task<bool> CheckUserPassword(User user, string password)
        {
            var appUser = await GetAppUser(user.Id);
            return await _userManager.CheckPasswordAsync(appUser, password);
        }
        public async Task<List<string>> GetUserRole(User user)
        {
            var appUser = await GetAppUser(user.Id);
            var roles = await _userManager.GetRolesAsync(appUser);
            return roles.ToList();
        }
        public async Task<List<User>> GetUserWithRole(string role)
        {
            var users = await _userManager.GetUsersInRoleAsync(role);
            return users.Select(u => ToDomain(u)!).ToList();
        }
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            var normalized = _userManager.NormalizeEmail(email);
            return await _context.Set<AppUser>().AnyAsync(u => u.NormalizedEmail == normalized);
        }

        public async Task<List<User>> GetAllAsync(
            Expression<Func<User, bool>>? predicate = null,
            bool tracking = false,
            int? page = null,
            int? count = null,
            Expression<Func<User, object>>? orderBy = null,
            bool descending = false)
        {
            IQueryable<AppUser> query = _context.Set<AppUser>();
            if (!tracking)
                query = query.AsNoTracking();

            if (predicate != null)
                query = query.Where(UserExpressionConverter.Convert(predicate));

            if (orderBy != null)
            {
                var converted = UserExpressionConverter.Convert(orderBy);
                query = descending ? query.OrderByDescending(converted) : query.OrderBy(converted);
            }

            if (page.HasValue && count.HasValue)
                query = query.Skip((page.Value - 1) * count.Value).Take(count.Value);

            var users = await query.ToListAsync();
            return users.Select(u => ToDomain(u)!).ToList();
        }
        public async Task<int> GetCount(Expression<Func<User, bool>> predicate)
            => await _context.Set<AppUser>().Where(UserExpressionConverter.Convert(predicate)).CountAsync();
        public async Task DeleteAsync(Expression<Func<User, bool>> predicate)
            => await _context.Set<AppUser>().Where(UserExpressionConverter.Convert(predicate)).ExecuteDeleteAsync();

        public void Update(User user)
        {
            var appUser = _context.Set<AppUser>().Find(user.Id)
                ?? throw new InvalidOperationException($"User {user.Id} not found.");
            appUser.UserName = user.UserName;
            appUser.Email = user.Email;
            appUser.EmailConfirmed = user.EmailConfirmed;
            appUser.FirstName = user.FirstName;
            appUser.LastName = user.LastName;
            appUser.BirthDate = user.BirthDate;
            appUser.Gender = user.Gender;
            appUser.City = user.City;
            appUser.Address = user.Address;
            appUser.UpdatedOn = user.UpdatedOn;
        }

        private async Task<AppUser> GetAppUser(Guid id)
            => await _userManager.FindByIdAsync(id.ToString())
                ?? throw new InvalidOperationException($"User {id} not found.");

        private static AppUser ToAppUser(User u) => new()
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            EmailConfirmed = u.EmailConfirmed,
            FirstName = u.FirstName,
            LastName = u.LastName,
            BirthDate = u.BirthDate,
            Gender = u.Gender,
            City = u.City,
            Address = u.Address,
            CreatedAt = u.CreatedAt,
            UpdatedOn = u.UpdatedOn
        };

        private static User? ToDomain(AppUser? u) => u == null ? null : new User
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            EmailConfirmed = u.EmailConfirmed,
            FirstName = u.FirstName,
            LastName = u.LastName,
            BirthDate = u.BirthDate,
            Gender = u.Gender,
            City = u.City,
            Address = u.Address,
            CreatedAt = u.CreatedAt,
            UpdatedOn = u.UpdatedOn
        };
    }
}
