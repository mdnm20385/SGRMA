using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico.Interface
{
    public interface IRelatorioService
    {
        Task<List<RelatorioDto>> Lista();
        Task<List<RelatorioDto>> GetRelatorioByContador(int contador);
        Task<List<RelatorioDto>> EditalPcsPorProvincia(string prov, string sexo,string reportName);
        Task<List<RelatorioDto>> EditalIncorporacaoPorProvincia(string prov, string sexo, string reportName,string turno);
    }
}
