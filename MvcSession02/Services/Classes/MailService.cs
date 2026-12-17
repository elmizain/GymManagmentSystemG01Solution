using GymManagmentSystemG01.MailHelpers;
using GymManagmentSystemG01.Services.Interfaces;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymManagmentSystemG01.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _settings;
        public MailService(IOptions<MailSettings> options)
        {
            _settings = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage { Subject = email.Subject };

            mail.From.Add(new MailboxAddress(_settings.DisplayName,_settings.Email));

            mail.To.Add(MailboxAddress.Parse(email.To));

            mail.Body = new TextPart("html") { Text = email.Body };


            //2) Connection smtp ser 

            using var smtp = new SmtpClient(); //MailKit.Net.Smtp, not System.Net.Mail

            await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(_settings.Email, _settings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
