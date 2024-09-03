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
    public class EspecialidadeService : IEspecialidadeService
    {
        private readonly IGenericRepository<Especialidade> _especialidadeRepository;
        private readonly IMapper _mapper;

        public EspecialidadeService(IGenericRepository<Especialidade> especialidadeRepository, IMapper mapper)
        {
            _especialidadeRepository = especialidadeRepository;
            _mapper = mapper;
        }
        public async Task<List<EspecialidadeDto>> Lista()
        {
            try
            {
                var listaEspecialidade = await _especialidadeRepository.Consultar();
                return _mapper.Map<List<EspecialidadeDto>>(listaEspecialidade.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<EspecialidadeDto>> Lista(string descricao)
        {
            try
            {

                var qry = string.Empty;
                qry = !string.IsNullOrEmpty(descricao) ? $@"select * from Especialidade where lTrim(rTrim(descricao)) like '%{descricao.Trim()}%'
                            order by codEspecialidade" : $@"select * from Especialidade
                            order by codEspecialidade";
                
                var especialidadeDt = await _especialidadeRepository.GetObjectList(qry);
                var result = _mapper.Map<List<Especialidade>, List<EspecialidadeDto>>(especialidadeDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }
        
        public async Task<EspecialidadeDto> Criar(EspecialidadeDto modelo)
        {
            try
            {
                modelo.EspecialidadeStamp = Pbl.Stamp().Trim();
                var especialidadeCriado = await _especialidadeRepository.Criar(_mapper.Map<Especialidade>(modelo));
                if (string.IsNullOrEmpty(especialidadeCriado.EspecialidadeStamp))
                {
                    throw new TaskCanceledException("Nao foi possivel criar especialidade");
                }

                var query = await _especialidadeRepository.Consultar(u => u.EspecialidadeStamp == especialidadeCriado.EspecialidadeStamp);
                especialidadeCriado = query.First();

                return _mapper.Map<EspecialidadeDto>(especialidadeCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(EspecialidadeDto modelo)
        {
            try
            {
                var especialidadeModelo = _mapper.Map<Especialidade>(modelo);
                var especialidadeEncontrado = await _especialidadeRepository.Obter(u => u.EspecialidadeStamp == modelo.EspecialidadeStamp);
                if (especialidadeEncontrado == null)
                {
                    throw new TaskCanceledException("Especialidade nao existe");
                }
                #region Passarem de Parametro

                especialidadeEncontrado.CodEspecialidade = especialidadeModelo.CodEspecialidade;
                especialidadeEncontrado.Ramo = especialidadeModelo.Ramo;
                especialidadeEncontrado.Familia = especialidadeModelo.Familia;
                especialidadeEncontrado.Grupo = especialidadeModelo.Grupo;
                especialidadeEncontrado.Fge = especialidadeModelo.Fge;
                especialidadeEncontrado.CodigoEspecial = especialidadeModelo.CodigoEspecial;
                especialidadeEncontrado.Descricao = especialidadeModelo.Descricao;
                especialidadeEncontrado.Qcriou = especialidadeModelo.Qcriou;
                especialidadeEncontrado.Qcdatahora = especialidadeModelo.Qcdatahora;
                especialidadeEncontrado.Qalterou = especialidadeModelo.Qalterou;
                especialidadeEncontrado.Qadatahora = especialidadeModelo.Qadatahora;
                especialidadeEncontrado.OrgaoStamp = especialidadeModelo.OrgaoStamp;
        #endregion

        bool resposta = await _especialidadeRepository.Editar(especialidadeEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar especialidade");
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
                var especialidadeEncontrado = await _especialidadeRepository.Obter(u =>
                    u.EspecialidadeStamp == id);
                if (especialidadeEncontrado == null)
                {
                    throw new TaskCanceledException("Especialidade nao existe");
                }

                bool resposta = await _especialidadeRepository.Eliminar(especialidadeEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar especialidade");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int coddocs = await _especialidadeRepository.Maxiomo("Especialidade", "codEspecialidade", "");
            return coddocs;
        }
    }
}
