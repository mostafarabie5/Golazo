using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Domain.Enums;
using Golazo.Backend.Domain.Interfaces;

namespace Golazo.Backend.Infrastructure.Seeds
{
    public class AdminSeeder
    {
        private readonly IUserRepository _userRepository;

        public AdminSeeder(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task ExecuteAsync()
        {

            string email = "";
            string password = "";

            #region Admin1
            email = "admin1@golazo.com";
            password = "AdminUser@123";

            AppUser user = new AppUser
            {
                Email = email,
                UserName = "Admin1",
                FirstName = "Site",
                LastName = "Administrator",
                BirthDate = DateOnly.Parse("2002-09-05"),
                Gender = Gender.Male,
                City = "Cairo",
                EmailConfirmed = true
            };

            if (!await _userRepository.ExistAsync(u => u.NormalizedEmail == email.Normalize()))
            {
                await _userRepository.CreateNewUser(user, password);

                await _userRepository.AddRolesAsync(user, UserRoles.Admin.ToString());
            }

            #endregion
        }
    }
}
