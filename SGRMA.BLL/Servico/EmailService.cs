using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using MailKit.Security;
using MimeKit.Text;
using MimeKit;
using MailKit.Net.Smtp;

namespace SGRMA.BLL.Servico
{
    public  class EmailService : IEmailService
    {
        public async Task<string> SendEmailAsync(MailrequestDto mailrequest, EmailSettingsDto emailSettings)
        {
            try
            {
                var email = new MimeMessage();
                email.Sender = MailboxAddress.Parse(emailSettings.Email);
                email.To.Add(MailboxAddress.Parse(mailrequest.ToEmail));
                email.Subject = mailrequest.Subject;
                var builder = new BodyBuilder();
                builder.HtmlBody = mailrequest.Body;
                email.Body = builder.ToMessageBody();
                using var smtp = new SmtpClient();
                smtp.Connect(emailSettings.Host, emailSettings.Port, SecureSocketOptions.StartTls);
                smtp.Authenticate(emailSettings.Email, emailSettings.Password);
                await smtp.SendAsync(email);
                smtp.Disconnect(true);

                return "Enviado com sucesso";
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
        
    }
}
