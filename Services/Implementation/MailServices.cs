using Microsoft.Extensions.Options;
using Portfolio.Api.Configurations;
using System.Net;
using System.Net.Mail;

namespace Portfolio.Api.Services.Implementation
{
    public class MailService
    {
        private readonly SmtpSettings _smtpSettings;
        private readonly SecuritySettings _securitySettings;

        public MailService(IOptions<SmtpSettings> optionsSmtp, IOptions<SecuritySettings> optionsSecurity )
        {
            _smtpSettings = optionsSmtp.Value;
            _securitySettings = optionsSecurity.Value;
        }

        public async Task SendOtpEmailAsync(string otp)
        {
            using var client = new SmtpClient(_smtpSettings.Server)
            {
                Port = _smtpSettings.Port,
                Credentials = new NetworkCredential(_smtpSettings.SenderEmail, _smtpSettings.AppPassword),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpSettings.SenderEmail, "Cosmos Portfolio Admin"),
                Subject = "Your Security Access Code",
                Body = $@"
                <h3>Security Verification</h3>
                <p>Use the code below to access your admin panel:</p>
                <h2 style='color: #2e6c80;'>{otp}</h2>
                <p>This code will expire in 5 minutes.</p>",
                IsBodyHtml = true,
            };
            mailMessage.To.Add(_securitySettings.RecieverEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}
