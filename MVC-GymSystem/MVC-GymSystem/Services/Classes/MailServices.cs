using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MVC_GymSystem.MailHelpers;
using MVC_GymSystem.Services.Interfaces;

namespace MVC_GymSystem.Services.Classes
{
    public class MailServices : IMailServices
    {
        private readonly MailSettings _options;

        public MailServices(IOptions<MailSettings>options)
                {
           _options = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_options.DisplayName, _options.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text= email.Body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_options.Host,_options.Port,MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_options.Email, _options.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);

        }
    }
}
