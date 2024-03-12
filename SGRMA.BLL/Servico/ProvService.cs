using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using SGRMA.BLL.GetObject;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DAL.Repository.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.BLL.Servico
{
    public class ProvService : IProvService
    {
        private readonly IGenericRepository<Prov> _provRepository;
        private readonly IMapper _mapper;

        public ProvService(IGenericRepository<Prov> provRepository, IMapper mapper)
        {
            _provRepository = provRepository;
            _mapper = mapper;
        }
        public async Task<List<ProvDto>> Lista()
        {
            try
            {
                var qry = $"select * from prov order by codprov";
                var provDt = _provRepository.GetDataTable(qry).Result;
                var provlist = new List<ProvDto>();
                foreach(DataRow dr in provDt.Rows)
                {
                    var provDto = new ProvDto();
                    provDto.Codprov = Convert.ToDecimal(dr["codprov"]);
                    provDto.Provchave = dr["provchave"].ToString()!.Trim();
                    provDto.Descricao = dr["descricao"].ToString()!.Trim();
                    provDto.Paiseschave = dr["paiseschave"].ToString()!.Trim();
                    provlist.Add(provDto);
                }

                return provlist;
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<ProvDto>> GetProvByCprms(string cprm)
        {
            try
            {
                if (!string.IsNullOrEmpty(cprm))
                {
                    if (cprm.Contains("Zamb"))
                    {
                        cprm = "Zambezia";
                    }
                }

                var qry = !string.IsNullOrEmpty(cprm) ? $"select * from prov where descricao='{cprm!.Trim()}'" : $"select * from prov";
                var provDt = _provRepository.GetDataTable(qry).Result;
                var provlist = new List<ProvDto>();
                foreach (DataRow dr in provDt.Rows)
                {
                    var provDto = new ProvDto();
                    provDto.Codprov = Convert.ToDecimal(dr["codprov"]);
                    provDto.Provchave = dr["provchave"].ToString()!.Trim();
                    provDto.Descricao = dr["descricao"].ToString()!.Trim();
                    provDto.Paiseschave = dr["paiseschave"].ToString()!.Trim();
                    provlist.Add(provDto);
                }

                return provlist;

            }
            catch
            {
                throw;
            }
        }

        public async Task<ProvDto> Criar(ProvDto modelo)
        {
            try
            {
                modelo.Provchave = Pbl.Stamp().Trim();
                var provCriado = await _provRepository.Criar(_mapper.Map<Prov>(modelo));
                if (string.IsNullOrEmpty(provCriado.Provchave))
                {
                    throw new TaskCanceledException("Nao foi possivel criar provincia");
                }

                var query = await _provRepository.Consultar(u => u.Provchave == provCriado.Provchave);
                provCriado = query.First();

                return _mapper.Map<ProvDto>(provCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(ProvDto modelo)
        {
            try
            {
                var provModelo = _mapper.Map<Prov>(modelo);
                var provEncontrado = await _provRepository.Obter(u => u.Provchave == modelo.Provchave);
                if (provEncontrado == null)
                {
                    throw new TaskCanceledException("Provincia nao existe");
                }

                provEncontrado.Codprov = provModelo.Codprov;
                provEncontrado.Descricao = provModelo.Descricao;
                provEncontrado.Paiseschave = provModelo.Paiseschave;
                bool resposta = await _provRepository.Editar(provEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar provincia");
                return resposta;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(string id)
        {
            try
            {
                var provEncontrado = await _provRepository.Obter(u =>
                    u.Provchave == id);
                if (provEncontrado == null)
                {
                    throw new TaskCanceledException("Provincia nao existe");
                }

                bool resposta = await _provRepository.Eliminar(provEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar provincia");

                return resposta;
            }
            catch
            {
                throw;
            }
        }
        

        public async Task<int> GetMaxCodigo(string provchave)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(provchave))
            {
                condicao = $"lTrim(rTrim(provchave))='{provchave.Trim()}'";
            }

            int codlocalid = await _provRepository.Maxiomo("prov", "codprov", condicao);
            return codlocalid;
        }

        public ProvDto GetProvDesc(string descricao)
        {
            ProvDto provDto = new ProvDto();
            if (!string.IsNullOrEmpty(descricao))
            {
                var qry = $"select * from prov where lTrim(rTrim(descricao))='{descricao.Trim()}'";
                var provDt = _provRepository.GetDataTable(qry).Result;
                provDto.Provchave= provDt.Rows[0]["provchave"].ToString()?.Trim();
                provDto.Descricao = provDt.Rows[0]["descricao"].ToString()?.Trim();
                provDto.Codprov = Convert.ToDecimal(provDt.Rows[0]["codprov"]);

                return provDto;
            }
            else
            {
                return provDto;
            }
        }

        public async Task<string> GetProvchaves(string prov)
        {
            if (!string.IsNullOrEmpty(prov))
            {
                var qry = $"select * from prov where lTrim(rTrim(descricao))='{prov.Trim()}'";
                var provDt = _provRepository.GetDataTable(qry).Result;
                if (provDt.Rows.Count>0)
                {
                    var provchave = provDt.Rows[0]["provchave"].ToString()!.Trim();
                    return provchave;
                }
                else
                {
                    return "";
                }
                
            }
            else
            {
                return "";
            }
        }

        public ProvDto GetProvByChave(string recprovchave)
        {
            var provDto = new ProvDto();
            if (!string.IsNullOrEmpty(recprovchave))
            {
                var qry = $"select * from prov where lTrim(rTrim(provchave))='{recprovchave.Trim()}'";
                var provDt = _provRepository.GetDataTable(qry).Result;
                provDto.Codprov = Convert.ToDecimal(provDt.Rows[0]["codprov"]);
                provDto.Provchave = provDt.Rows[0]["provchave"].ToString();
                provDto.Descricao = provDt.Rows[0]["descricao"].ToString();
                provDto.Paiseschave = provDt.Rows[0]["paiseschave"].ToString();

                return provDto;
            }
            else
            {
                return provDto;
            }
        }

        public async Task<string> GetProvByStamp(string provchave)
        {
            var qry = $"select * from prov where lTrim(rTrim(provchave))='{provchave}'";
            var contratoDt = await _provRepository.GetDataTable(qry);
            return contratoDt.Rows.Count == 0 ? "" : contratoDt.Rows[0]["descricao"].ToString();
        }
    }
}
