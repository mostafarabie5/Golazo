namespace Golazo.Backend.Domain.Settings
{
    public class JwtSettings
    {
        public bool ValidateIssuer { get; set; }
        public bool ValidateAudience { get; set; }
        public string ValidAudience { get; set; } = null!;
        public string ValidIssuer { get; set; } = null!;
        public bool RequireExpirationTime { get; set; }
        public string SecretKey { get; set; } = null!;
    }
}
