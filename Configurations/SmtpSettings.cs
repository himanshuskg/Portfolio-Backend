namespace Portfolio.Api.Configurations
{
    public class SmtpSettings
    {
        public string Server { get; set; } = string.Empty;
        public int Port { get; set; }
        public string SenderEmail { get; set; } = string.Empty;
        public string RecieverEmail { get; set; } = string.Empty;
        public string AppPassword { get; set; } = string.Empty;
    }
}
