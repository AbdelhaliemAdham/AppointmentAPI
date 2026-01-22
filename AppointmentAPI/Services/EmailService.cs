using AppointmentAPI.Entities;
using AppointmentAPI.Utils;
using MimeKit;

namespace AppointmentAPI.Services
{
    public class EmailService(IConfiguration configuration)
    {
       
        public async Task SendEmailAsync(string to ,string subject,string body)
        {
           EmailSettings emailSettings = new EmailSettings();
            configuration.GetSection(Constants.EmailSettings).Bind(emailSettings);
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(emailSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = body
            };
            var sender = new MailKit.Net.Smtp.SmtpClient();
            await sender.ConnectAsync(emailSettings.SmtpServer, emailSettings.SmtpPort,false);
            await sender.AuthenticateAsync(emailSettings.SenderEmail, emailSettings.Password);
            await sender.SendAsync(email);
            await sender.DisconnectAsync(true);
        }
    }
}
