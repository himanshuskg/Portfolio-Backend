namespace Portfolio.Api.Configurations
{
    public class SmtpSettings
    {
        public string Server { get; set; }
        public int Port { get; set; }
        public string SenderEmail { get; set; }
        public string RecieverEmail { get; set; }
        public string AppPassword { get; set; }
    }
}
