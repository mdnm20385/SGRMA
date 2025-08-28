using System;
using System.Collections.Generic;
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
    public class LocalidService:ILocalidService
    {
        private readonly IGenericRepository<Localid> _localidRepository;
        private readonly IMapper _mapper;
        private readonly IPostoAdministrativoService _postoAdministrativoService;

        public LocalidService(IGenericRepository<Localid> localidRepository, IMapper mapper, IPostoAdministrativoService postoAdministrativoService)
        {
            _localidRepository = localidRepository;
            _mapper = mapper;
            _postoAdministrativoService = postoAdministrativoService;
        }
        public async Task<List<LocalidDto>> Lista()
        {
            try
            {
                var listaRoles = await _localidRepository.Consultar();
                return _mapper.Map<List<LocalidDto>>(listaRoles.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<LocalidDto>> Lista(string padchave)
        {
            var qry = $"select * from localid where lTrim(rTrim(padchave)) ='{padchave.Trim()}'";
            var localid = await _localidRepository.GetObjectList(qry);
            var localidList = _mapper.Map<List<Localid>, List<LocalidDto>>(localid);
            return localidList;
        }

        public async Task<List<LocalidDto>> GetLocalidByPad(string padchave)
        {
            try
            {
                var qry = $"select * from localid where lTrim(rTrim(padchave)) ='{padchave.Trim()}'";
                var localid = await _localidRepository.GetObjectList(qry);
                var localidList = _mapper.Map<List<Localid>, List<LocalidDto>>(localid);
                return localidList;
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<LocalidDto> Criar(LocalidDto modelo)
        {
            try
            {
                modelo.Localidchave = Pbl.Stamp().Trim();
                var localidadeCriado = await _localidRepository.Criar(_mapper.Map<Localid>(modelo));
                if (string.IsNullOrEmpty(localidadeCriado.Localidchave))
                {
                    throw new TaskCanceledException("Não foi possivel criar localidade");
                }

                var query = await _localidRepository.Consultar(u => u.Localidchave == localidadeCriado.Localidchave);
                localidadeCriado = query.First();

                return _mapper.Map<LocalidDto>(localidadeCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(LocalidDto modelo)
        {
            try
            {
                var localidModelo = _mapper.Map<Localid>(modelo);
                var localidadEncontrado = await _localidRepository.Obter(u => u.Localidchave == modelo.Localidchave);
                if (localidadEncontrado == null)
                {
                    throw new TaskCanceledException("Localidade não existe");
                }
                localidadEncontrado.Codlocalid = localidModelo.Codlocalid;
                localidadEncontrado.Descricao = localidModelo.Descricao;
                localidadEncontrado.Padchave = localidModelo.Padchave;
                localidadEncontrado.Codpad = localidModelo.Codpad;

                bool resposta = await _localidRepository.Editar(localidadEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar localidade");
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
                var localidEncontrado = await _localidRepository.Obter(u =>
                    u.Localidchave == id);
                if (localidEncontrado == null)
                {
                    throw new TaskCanceledException("Localidade nao existe");
                }

                bool resposta = await _localidRepository.Eliminar(localidEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar localidade");

                return resposta;
            }
            catch
            {
                throw;
            }
        }
        

        public async Task<int> GetMaxCodigo(string padchave)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(padchave))
            {
                condicao = $"lTrim(rTrim(padchave))='{padchave.Trim()}'";
            }

            int codlocalid = await _localidRepository.Maxiomo("localid", "codlocalid", condicao);
            return codlocalid;
        }

        public LocalidDto GetLocalidDesc(string descricao)
        {
            if (!string.IsNullOrEmpty(descricao))
            {
                var qry = $"select * from localid where lTrim(rTrim(descricao))='{descricao.Trim()}'";
                var localid = _localidRepository.GetObject(qry).Result;
                var localidDto = _mapper.Map<Localid, LocalidDto>(localid);
                return localidDto;
            }
            else
            {
                return null;
            }
        }
        
        public async Task<List<LocalidDto>> GetLocalidByPadDesc(string pad)
        {
            try
            {
                if (!string.IsNullOrEmpty(pad))
                {
                    var padchave = await _postoAdministrativoService.GetPadchaveByPad(pad);

                    var qry = $"select * from localid where lTrim(rTrim(padchave)) ='{padchave.Trim()}'";
                    var dt = await _localidRepository.GetObjectList(qry);
                    var localidList = _mapper.Map<List<Localid>, List<LocalidDto>>(dt);
                    return localidList;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }

        public async Task<string> GetLocalidchaveByLocal(string localid)
        {
            try
            {
                if (!string.IsNullOrEmpty(localid))
                {
                    var qry = $"select * from localid where lTrim(rTrim(descricao)) ='{localid.Trim()}'";
                    var localidUnica = await _localidRepository.GetObject(qry);
                    return localidUnica != null ? localidUnica.Localidchave!.Trim() : "";
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                throw new TaskCanceledException(ex.Message);
            }
        }
        
        public LocalidDto GetLocalidByChave(string localidchave)
        {
            if (!string.IsNullOrEmpty(localidchave))
            {
                var qry = $"select * from localid where lTrim(rTrim(localidchave))='{localidchave.Trim()}'";
                var localidDt = _localidRepository.GetObject(qry).Result;
                var localidDto = _mapper.Map<Localid, LocalidDto>(localidDt);
                return localidDto;
            }
            else
            {
                return null;
            }
        }
    }
}
