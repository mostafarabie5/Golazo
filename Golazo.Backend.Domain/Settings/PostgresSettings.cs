namespace Golazo.Backend.Domain.Settings
{
    public class PostgresSettings
    {
        public string Host { get; set; } = null!;
        public string User { get; set; } = null!;
        public string Password { get; set; } = null!;
        public int Port { get; set; }
        public string DB { get; set; } = null!;
    }
}
