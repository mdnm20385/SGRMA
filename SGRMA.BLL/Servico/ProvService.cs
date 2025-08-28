using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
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
                var provQuery = (await _provRepository.Consultar()).AsNoTracking();
                var prov = await provQuery.OrderBy(x=>x.Codprov).ToListAsync();
                return _mapper.Map<List<Prov>, List<ProvDto>>(prov);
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
                var provQuery = (await _provRepository.Consultar()).AsNoTracking();
                var lista=new List<Prov>();
                if (!string.IsNullOrEmpty(cprm))
                {
                    lista = await provQuery.Where(x=>x.Descricao.Equals(cprm)).OrderBy(x => x.Codprov).ToListAsync();
                }
                else
                {
                    lista = await provQuery.OrderBy(x => x.Codprov).ToListAsync();
                }
                var result = _mapper.Map<List<Prov>, List<ProvDto>>(lista);

                return result;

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

        public async Task<ProvDto> GetProvDesc(string descricao)
        {
            var provDto = new ProvDto();
            if (!string.IsNullOrEmpty(descricao))
            {
                if (descricao.Contains("Zamb"))
                {
                    descricao = "Zambezia";
                }
                
                var provQuery = (await _provRepository.Consultar()).AsNoTracking();
                var prov = await provQuery.Where(x => x.Descricao.Equals(descricao)).FirstOrDefaultAsync();
                return _mapper.Map<Prov,ProvDto>(prov);
            }
            else
            {
                return provDto;
            }
        }

        public async Task<string> GetProvchaves(string prov)
        {
            var provQuery = (await _provRepository.Consultar()).AsNoTracking();
            var provs = await provQuery.Where(x => x.Descricao.Equals(prov)).FirstOrDefaultAsync();
            var provDto = _mapper.Map<Prov, ProvDto>(provs);
            return provDto?.Provchave ?? "";
        }

        public async Task<ProvDto> GetProvByChave(string recprovchave)
        {
            var provQuery = (await _provRepository.Consultar()).AsNoTracking();
            var prov = await provQuery.Where(x => x.Provchave.Equals(recprovchave)).FirstOrDefaultAsync();
            var provDto = _mapper.Map<Prov, ProvDto>(prov);
            return provDto;
        }

        public async Task<string> GetProvByStamp(string provchave)
        {
            var provQuery = (await _provRepository.Consultar()).AsNoTracking();
            var prov = await provQuery.Where(x => x.Provchave.Equals(provchave)).FirstOrDefaultAsync();
            var provDto = _mapper.Map<Prov, ProvDto>(prov);
            return provDto?.Descricao??"";
        }
    }
}
