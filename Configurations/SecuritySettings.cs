namespace Portfolio.Api.Configurations
{
    public class SecuritySettings
    {
        public string HmacSecret { get; set; } = string.Empty;
        public string JwtKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string RecieverEmail { get; set; } = string.Empty;
    }
}
