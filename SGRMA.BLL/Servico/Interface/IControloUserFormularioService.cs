using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IControloUserFormularioService
    {
        Task<PaginationResponse<List<ControloUserFormularioDto>>> GetControloUserFormulario(string username,string login, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize);
    }
}
