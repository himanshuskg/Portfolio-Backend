using Microsoft.Extensions.Options;
using Portfolio.Api.Configurations;
using System.Net;
using System.Net.Mail;

namespace Portfolio.Api.Services
{
    public class MailService
    {
        private readonly SmtpSettings _settings;

        public MailService(IOptions<SmtpSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendOtpEmailAsync(string otp)
        {
            using var client = new SmtpClient(_settings.Server)
            {
                Port = _settings.Port,
                Credentials = new NetworkCredential(_settings.SenderEmail, _settings.AppPassword),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, "Cosmos Portfolio Admin"),
                Subject = "Your Security Access Code",
                Body = $@"
                <h3>Security Verification</h3>
                <p>Use the code below to access your admin panel:</p>
                <h2 style='color: #2e6c80;'>{otp}</h2>
                <p>This code will expire in 5 minutes.</p>",
                IsBodyHtml = true,
            };

            // Using your "Plus" trick for better tracking
            mailMessage.To.Add("dev.himanshusahu+auth@gmail.com");

            await client.SendMailAsync(mailMessage);
        }
    }
}
