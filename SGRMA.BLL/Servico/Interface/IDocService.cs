using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IDocService
    {
        Task<List<DocDto>> Lista();
        Task<PaginationResponse<List<DocDto>>> Lista(string descricao,string tabela, int currentNumber, int pagesize);
        Task<DocDto> Criar(DocDto modelo);
        Task<bool> Editar(DocDto modelo);
        Task<bool> Eliminar(string id);
        Task<int> GetMaxCodigo();
        DocDto GetDoc(string recenDocumento);
        Task<string> GetDocumentoDesc(string doc);
        DocDto GetDocByDocchave(string docchave);
    }
}
