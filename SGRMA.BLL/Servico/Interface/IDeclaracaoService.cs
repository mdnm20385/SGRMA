using SGRMA.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IDeclaracaoService
    {
        Task<List<DeclaracaoDto>> Lista();
    }
}
