namespace Portfolio.Api.Configurations
{
    public class SecuritySettings
    {
        public string HmacSecret { get; set; }
        public string JwtKey { get; set; }
        public string Issuer { get; set; } 
        public string Audience { get; set; } 
    }
}
