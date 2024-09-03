using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IControloUserSistemaService
    {
        Task<List<ControloUserSistemaDto>> Lista(bool activo);
        Task<int> GetMaxCodigo(string userchave);
        Task<ControloUserSistemaDto> GetControloUserSistemas(string userchave);
        Task<ControloUserSistemaDto> Update(ControloUserSistemaDto cont, string loginOut);
        Task<ControloUserSistemaDto> GetControloUserSist(string userchave);
        Task<ControloUserSistemaDto> Criar(ControloUserSistemaDto controloUser);
        Task<bool> Editar(ControloUserSistemaDto controloUserSist);
        Task<bool> Eliminar(string id);
    }
}
