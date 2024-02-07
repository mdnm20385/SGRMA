using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;

namespace SGRMA.BLL.Servico
{
    public class ControlarFirmPcsIntroduzidaService : IControlarFirmPcsIntroduzidaService
    {
        private readonly IGenericRepository<SituacaoDto> _sitRepository;
        private readonly IMapper _mapper;

        public ControlarFirmPcsIntroduzidaService(IGenericRepository<SituacaoDto> sitRepository, IMapper mapper)
        {
            _sitRepository = sitRepository;
            _mapper = mapper;
        }
        public async Task<List<SituacaoDto>> GetSituacaoList()
        {
            var qry = "select distinct situacao from mancebo where lTrim(rTrim(situacao)) <> 'Activo' and situacao <> 'Inactivo' order by situacao";
            var controlo = await _sitRepository.GetDataTable(qry);
            var controloDto = new SituacaoDto();
            var controloList = GetObjectInstance.ConvertDataTable(controlo, controloDto);
            return controloList;
        }

        public async Task<List<ManceboDto>> GetFirmPcs(string prov, string dist, string pad, string localid, string situacao, string dataInicio,
            string dataFim)
        {
            var cond = string.Empty;

            if (!string.IsNullOrEmpty(prov))
            {
                cond = cond + $" m.cprm = '{prov.Trim()}'";
            }


            if (!string.IsNullOrEmpty(dist))
            {
                cond = cond + $" and prdist = '{dist.Trim()}'";
            }


            if (!string.IsNullOrEmpty(pad))
            {
                cond = cond + $" and prpadm = '{pad.Trim()}'";
            }

            if (!string.IsNullOrEmpty(localid))
            {
                cond = cond + $" and prlocalid = '{localid.Trim()}'";
            }


            var dataIni = Convert.ToDateTime(dataInicio);
            var dataFi = Convert.ToDateTime(dataFim);
            var periodo = $"convert(datetime, convert(varchar(10), qcdatahora, 102)) between convert(datetime,'{dataIni:yyyy/MM/dd}') and convert(datetime,'{dataFi:yyyy/MM/dd}')";

            var qry = $"select * from mancebo m where {cond} and {periodo} and lTrim(rTrim(situacao))='{situacao.Trim()}'";

            var manceboDt = await _sitRepository.GetDataTable(qry);
            var situacaoDto = new ManceboDto();
            var situacaoList = GetObjectInstance.ConvertDataTable(manceboDt, situacaoDto);
            return situacaoList;
        }
        

    }
}
