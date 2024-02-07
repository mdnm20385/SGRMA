using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IEmailService
    {
         Task<string> SendEmailAsync(MailrequestDto mailrequest, EmailSettingsDto emailSettings);
    }
}
