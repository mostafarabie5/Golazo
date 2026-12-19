namespace Golazo.Backend.Infrastructure.Persistence.Options
{
    public class PostgresOptions
    {
        public const string SectionName = "Postgres";

        public string Host { get; set; } = null!;
        public string User { get; set; } = null!;
        public string Password { get; set; } = null!;
        public int Port { get; set; }
        public string DB { get; set; } = null!;
    }
}
