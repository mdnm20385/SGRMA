using SGRMA.BLL.Servico.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SGRMA.DTO;
using AutoMapper;
using SGRMA.DAL.Repository.Interface;
using SGRMA.Model;
using SGRMA.BLL.GetObject;
using System.Security.Cryptography;

namespace SGRMA.BLL.Servico
{
    public class ControloUserSistemaService: IControloUserSistemaService
    {
        private readonly IGenericRepository<ControloUserSistema> _controloUserSistRepository;
        private readonly IMapper _mapper;
        public ControloUserSistemaService(IGenericRepository<ControloUserSistema> controloUserSistRepository, IMapper mapper)
        {
            _controloUserSistRepository = controloUserSistRepository;
            _mapper = mapper;
        }

        public async Task<List<ControloUserSistemaDto>> Lista(bool activo)
        {
            try
            {
                var listaControloUserSist = await _controloUserSistRepository.Consultar();
                listaControloUserSist.Where(x => x.Activo == activo);
                return _mapper.Map<List<ControloUserSistemaDto>>(listaControloUserSist.ToList());
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo(string userchave)
        {
            var condicao = string.Empty;
            if (!string.IsNullOrEmpty(userchave))
            {
                condicao = $"userchave='{userchave}'";
            }

            int codUserSist = await _controloUserSistRepository.Maxiomo("ControloUserSistema", "codigo", condicao);
            return codUserSist;
        }

        public async Task<ControloUserSistemaDto> GetControloUserSistemas(string userchave)
        {
            var controloUserSist = new ControloUserSistemaDto();
            if (!string.IsNullOrEmpty(userchave))
            {
                var qry = $"select * from ControloUserSistema where lTrim(rTrim(userchave))='{userchave.Trim()}' and codigo=ISNULL(max(codigo),0)";
                var controloUserSistDt = await _controloUserSistRepository.GetObject(qry);
                controloUserSist = _mapper.Map<ControloUserSistema, ControloUserSistemaDto>(controloUserSistDt);
                return controloUserSist;
            }
            else
            {
                return controloUserSist;
            }
        }

        public async Task<ControloUserSistemaDto> Update(ControloUserSistemaDto cont,string loginOut)
        {
            var controloUserSist=new ControloUserSistemaDto();
            
            var qry = string.Empty;
            if (loginOut == "login")
            {
                qry = $"update ControloUserSistema set activo=1,dataInicio=convert(datetime,'{cont.DataInicio:yyyy/MM/dd HH:mm:ss}'),horaInicio='{cont.HoraInicio}', contadorEntrada={cont.ContadorEntrada} where userchave='{cont.Userchave.Trim()}' and codigo=(SELECT MAX(codigo) FROM ControloUserSistema)";
            }
            else if (loginOut == "out")
            {
                qry = $"update ControloUserSistema set activo=0,dataFim=convert(datetime,'{cont.DataFim:yyyy/MM/dd HH:mm:ss}'),horaFim='{cont.HoraFim}', contadorSaida={cont.ContadorSaida} where userchave='{cont.Userchave.Trim()}' and codigo=(SELECT MAX(codigo) FROM ControloUserSistema)";
            }else if (loginOut == "permitir")
            {
                qry = $"update ControloUserSistema set dataInicioDefault=convert(datetime,'{cont.DataInicioDefault:yyyy/MM/dd HH:mm:ss}'),dataFimDefault=convert(datetime,'{cont.DataFimDefault:yyyy/MM/dd HH:mm:ss}') where userchave='{cont.Userchave.Trim()}' and codigo=(SELECT MAX(codigo) FROM ControloUserSistema)";
            }

            var controloUserSistDt = await _controloUserSistRepository.InsertOrUpdate(qry);
            if (controloUserSistDt == "1")
            {
                controloUserSist = await GetControloUserSist(cont.Userchave.Trim());
            }

            return controloUserSist;
        }

        public async Task<ControloUserSistemaDto> GetControloUserSist(string userchave)
        {
            var qry = $"select * from ControloUserSistema where userchave='{userchave}' and convert(datetime, convert(varchar(10), dataInicio, 102)) = convert(datetime,'{DateTime.Now:yyyy/MM/dd}') and codigo=(SELECT MAX(codigo) FROM ControloUserSistema)";
            var cont = await _controloUserSistRepository.GetObject(qry);
            return _mapper.Map<ControloUserSistemaDto>(cont);
        }

        public async Task<ControloUserSistemaDto> Criar(ControloUserSistemaDto modelo)
        {
            try
            {
                modelo.ControloUserSistemaStamp = Pbl.Stamp().Trim();
                var controloUserSistCriado = await _controloUserSistRepository.Criar(_mapper.Map<ControloUserSistema>(modelo));
                if (string.IsNullOrEmpty(controloUserSistCriado.ControloUserSistemaStamp))
                {
                    throw new TaskCanceledException("Não foi possivel criar " + modelo.Descricao);
                }

                var query = await _controloUserSistRepository.Consultar(u => u.ControloUserSistemaStamp == controloUserSistCriado.ControloUserSistemaStamp);
                controloUserSistCriado = query.First();

                return _mapper.Map<ControloUserSistemaDto>(controloUserSistCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(ControloUserSistemaDto modelo)
        {
            try
            {
                var controloUserSistModelo = _mapper.Map<ControloUserSistema>(modelo);
                var controloUserSistEncontrado = await _controloUserSistRepository.Obter(u => u.ControloUserSistemaStamp == modelo.ControloUserSistemaStamp);
                if (controloUserSistEncontrado == null)
                {
                    throw new TaskCanceledException(modelo.Descricao + " não existe");
                }
                #region Passarem de Parametro
                controloUserSistEncontrado.DataInicioDefault = controloUserSistModelo.DataInicioDefault;
                controloUserSistEncontrado.DataInicio = controloUserSistModelo.DataInicio;
                controloUserSistEncontrado.HoraInicio = controloUserSistModelo.HoraInicio;
                controloUserSistEncontrado.DataFimDefault = controloUserSistModelo.DataFimDefault;
                controloUserSistEncontrado.DataFim = controloUserSistModelo.DataFim;
                controloUserSistEncontrado.HoraFim = controloUserSistModelo.HoraFim;
                controloUserSistEncontrado.Descricao = controloUserSistModelo.Descricao;
                #endregion

                bool resposta = await _controloUserSistRepository.Editar(controloUserSistEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel actualizar controlo user");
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
                var auxiliarEncontrado = await _controloUserSistRepository.Obter(u =>
                    u.ControloUserSistemaStamp == id.Trim());
                if (auxiliarEncontrado == null)
                {
                    throw new TaskCanceledException("Utilizador nao existe");
                }

                bool resposta = await _controloUserSistRepository.Eliminar(auxiliarEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Nao foi possivel eliminar controlo user");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

       
    }
}
