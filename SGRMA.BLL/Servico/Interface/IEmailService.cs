using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IEmailService
    {
         Task<bool> SendEmailAsync(MailrequestDto mailrequest, EmailSettingsDto emailSettings);
    }
}
