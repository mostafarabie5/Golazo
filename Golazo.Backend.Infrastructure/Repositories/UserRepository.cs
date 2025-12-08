using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Golazo.Backend.Infrastructure.Repositories
{
    public class UserRepository : Repository<AppUser>, IUserRepository
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        public UserRepository(ApplicationDbContext context, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager) : base(context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task CreateNewUser(AppUser user, string password)
        {
            await _userManager.CreateAsync(user, password);
        }
        public async Task AddRolesAsync(AppUser user, string role)
        {
            await _userManager.AddToRoleAsync(user, role);
        }
        public async Task AddRolesAsync(AppUser user, List<string> roles)
        {
            await _userManager.AddToRolesAsync(user, roles);
        }
        public async Task<AppUser?> FindByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }
        public async Task<AppUser?> FindByIdAsync(Guid userId)
        {
            return await _userManager.FindByIdAsync(userId.ToString());
        }
        public async Task<AppUser?> FindByNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }
        public async Task<bool> CheckUserPassword(AppUser user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }
        public async Task<List<string>> GetUserRole(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            return roles.ToList();
        }
        public async Task<List<AppUser>> GetUserWithRole(string role)
        {
            var users = await _userManager.GetUsersInRoleAsync(role);
            return users.ToList();
        }
        public async Task GetUserCount(string role)
        {
            //_context.Roles.Where(r=>r.Name)
            //_context.UserRoles.Where(ur=>ur)
        }
    }
}
