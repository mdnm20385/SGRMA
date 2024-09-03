using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IControlarUtilizadorService
    {
        Task<List<ControloDto>> Lista(string provchave, string userchave, string controlo, bool drm, string dataInicio, string dataFim, bool intervaloAnos);
        Task<List<ControloDto>> GetControlo();

        Task<List<ManceboDto>> GetManceboListas(string userchave, string descricaoEvento, string contador,string data);

    }
}
