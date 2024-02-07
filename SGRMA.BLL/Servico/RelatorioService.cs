using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class RelatorioService : IRelatorioService
    {
        private readonly IGenericRepository<Relatorio> _relatorioRepository;
        private readonly IMapper _mapper;

        public RelatorioService(IGenericRepository<Relatorio> relatorioRepository, IMapper mapper)
        {
            _relatorioRepository = relatorioRepository;
            _mapper = mapper;
        }
        public async Task<List<RelatorioDto>> Lista()
        {
            try
            {
                var listaRelatorio = await _relatorioRepository.Consultar();
                var listRelatorio = listaRelatorio.OrderBy(x => x.Contador);
                return _mapper.Map<List<RelatorioDto>>(listRelatorio.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<RelatorioDto>> GetRelatorioByContador(int contador)
        {
            var qry = $"select * from relatorio where contador={contador}";
            var reportDt = await _relatorioRepository.GetDataTable(qry);
            var reportList = GetRelatorioDtoList(reportDt);
            return reportList;
        }

        public async Task<List<RelatorioDto>> EditalPcsPorProvincia(string prov, string sexo, string reportName)
        {
            var qry = $"select * from Relatorio where prov='{prov.Trim()}' and sexoMancebo='{sexo.Trim()}' and reportName='{reportName.Trim()}' order by contador";
            var reportDt = await _relatorioRepository.GetDataTable(qry);
            var reportList = GetRelatorioDtoList(reportDt);
            return reportList;
        }

        public async Task<List<RelatorioDto>> EditalIncorporacaoPorProvincia(string prov, string sexo,string reportName,string turno)
        {
            var qry = $"select * from Relatorio where prov='{prov.Trim()}' and sexoMancebo='{sexo.Trim()}' and reportName='{reportName.Trim()}' and turno='{turno.Trim()}' order by contador";
            var reportDt = await _relatorioRepository.GetDataTable(qry);
            var reportList = GetRelatorioDtoList(reportDt);
            return reportList;
        }

        private List<RelatorioDto> GetRelatorioDtoList(DataTable relatorioDt)
        {
            var relatorioList = new List<RelatorioDto>();
            foreach (DataRow relato in relatorioDt.Rows)
            {
                var relatorio = new RelatorioDto();
                relatorio.RelatorioStamp = relato["relatorioStamp"].ToString();
                relatorio.Edital = relato["edital"].ToString();
                relatorio.ReportValue = (byte[])relato["reportValue"];
                relatorio.Contador = Convert.ToInt32(relato["contador"]);
                relatorio.Imprimir = Convert.ToBoolean(relato["imprimir"]);
                relatorio.Condicao = relato["condicao"].ToString();
                relatorio.ReportName = relato["reportName"].ToString();
                relatorio.Prov = relato["prov"].ToString();
                relatorio.Dist = relato["dist"].ToString();
                relatorio.Pad = relato["pad"].ToString();
                relatorio.SexoDelegado = relato["sexoDelegado"].ToString();
                relatorioList.Add(relatorio);
            }

            return relatorioList;
        }

    }
}
