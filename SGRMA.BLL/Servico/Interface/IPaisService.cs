using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IPaisService
    {
        Task<List<PaisesDto>> Lista();
        Task<List<PaisesDto>> Lista(string descricao);
        Task<PaisesDto> Criar(PaisesDto modelo);
        Task<bool> Editar(PaisesDto modelo);
        Task<bool> Eliminar(string id);
        Task<string> GetPaischave(string pais);
        PaisesDto GetPaisByChave(string paiseschave);
    }
}
