using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IControloUserFormularioService
    {
        Task<List<ControloUserFormularioDto>> GetControloUserFormulario(string username,string login, DateTime dataInicio, DateTime dataFim, bool intervaloAnos);
        Task<ControloUserFormularioDto> AddControlUserForms(string nomeUtilizador, string cprm, string login, string userchave, string inicioSessao, string fechoSessao, string abrirFormNormal, string fecharFormNormal,
            string textFormulario, string form, string text, string inicio, string fecho);
    }
}
