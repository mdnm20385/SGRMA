
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IPcsService
    {
        Task<List<PicDto>> Lista();
        Task<PaginationResponse<List<PcsManceboDto>>> GetPics(string nimNome, int currentNumber, int pagesize);
        Task<PicDto> Criar(PicDto modelo);
        Task<bool> Editar(PicDto modelo);
        Task<bool> Eliminar(string id);
    }
}
