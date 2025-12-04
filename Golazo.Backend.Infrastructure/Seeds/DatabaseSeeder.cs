namespace Golazo.Backend.Infrastructure.Seeds
{
    public class DatabaseSeeder
    {
        private readonly RoleSeeder _roleSeeder;
        public DatabaseSeeder(RoleSeeder roleSeeder)
        {
            _roleSeeder = roleSeeder;
        }

        public async Task ExecuteAsync()
        {
            await _roleSeeder.ExecuteAsymc();
        }
    }
}
