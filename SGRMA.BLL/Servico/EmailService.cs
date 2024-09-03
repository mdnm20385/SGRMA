using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using MailKit.Security;
using MimeKit;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;
using AutoMapper;

namespace SGRMA.BLL.Servico
{
    public  class EmailService : IEmailService
    {
        private readonly IGenericRepository<Usuar> _usuarRepository;
        private readonly IMapper _mapper;
        public EmailService(IGenericRepository<Usuar> usuarRepository, IMapper mapper)
        {
            _usuarRepository = usuarRepository;
            _mapper = mapper;
        }
        public async Task<bool> SendEmailAsync(MailrequestDto mailrequest, EmailSettingsDto emailSettings)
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

                using (var smtp = new SmtpClient())
                {
                    smtp.Connect(emailSettings.Host, emailSettings.Port, SecureSocketOptions.StartTls);
                    smtp.Authenticate(emailSettings.Email, emailSettings.Password);
                    await smtp.SendAsync(email);
                    smtp.Disconnect(true);
                    return true;
                }
                
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
            return false;

        }

        
    }
}
