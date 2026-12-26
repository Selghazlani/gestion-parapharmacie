using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Parapharmacie.Web.Services
{
    // Implémentation SMTP de l'interface IEmailSender utilisée par les pages Identity
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public EmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var smtp = _config.GetSection("Smtp");

            using var client = new SmtpClient(smtp["Host"], int.Parse(smtp["Port"]!))
            {
                EnableSsl = bool.Parse(smtp["EnableSsl"] ?? "true"),
                Timeout = 10000
            };
            if (!string.IsNullOrEmpty(smtp["User"]))
            {
                client.Credentials = new NetworkCredential(smtp["User"], smtp["Password"]);
            }

            var message = new MailMessage(
                new MailAddress(smtp["From"]!, smtp["FromName"]),
                new MailAddress(email))
            {
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };

            await client.SendMailAsync(message);
        }
    }
}
