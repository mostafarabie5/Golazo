namespace Golazo.Backend.Infrastructure.Seeds
{
    public class DatabaseSeeder
    {
        private readonly RoleSeeder _roleSeeder;
        private readonly AdminSeeder _adminSeeder;
        public DatabaseSeeder(RoleSeeder roleSeeder, AdminSeeder adminSeeder)
        {
            _roleSeeder = roleSeeder;
            _adminSeeder = adminSeeder;
        }

        public async Task ExecuteAsync()
        {
            await _roleSeeder.ExecuteAsymc();
            await _adminSeeder.ExecuteAsync();
        }
    }
}
