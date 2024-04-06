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
    public class MensagemSmsService : IMensagemSmsService
    {
        private readonly IGenericRepository<MensagemSms> _mensagemSmsRepository;
        private readonly IMapper _mapper;

        public MensagemSmsService(IGenericRepository<MensagemSms> mensagemSmsRepository, IMapper mapper)
        {
            _mensagemSmsRepository = mensagemSmsRepository;
            _mapper = mapper;
        }
        public async Task<List<MensagemSmsDto>> Lista()
        {
            try
            {
                var listaMensagemSms = await _mensagemSmsRepository.Consultar();
                return _mapper.Map<List<MensagemSmsDto>>(listaMensagemSms.ToList());
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<MensagemSmsDto>> Lista(string situacao)
        {
            try
            {

                var qry = string.Empty;
                if (!string.IsNullOrEmpty(situacao))
                {
                    qry = $@"select * from MensagemSms where lTrim(rTrim(tipoSituacao)) like '%{situacao.Trim()}%'
                            order by codMensagemSms";
                }
                else
                {
                    qry = $@"select * from MensagemSms
                            order by codMensagemSms";
                }

                //var mensagemSmsDto = await _mensagemSmsRepository.GetObjectPagination(currentNumber, pagesize, qry);
                //var result = ConvertToPaginationMensagemSmsDto(mensagemSmsDto);
                var mensagemSmsDt = await _mensagemSmsRepository.GetDataTable(qry);
                var result = await GetMensagemSmsDt(mensagemSmsDt);
                return  result;
            }
            catch
            {
                throw;
            }
        }

        private async Task<List<MensagemSmsDto>> GetMensagemSmsDt(DataTable mensagemSmsDt)
        {
            var mensagemList=new List<MensagemSmsDto>();
            foreach (var dr in mensagemSmsDt.AsEnumerable())
            {
                var mensagem= GetMensagemSmsDtDr(dr);
                mensagemList.Add(mensagem);
            }
            return mensagemList;
        }

        private MensagemSmsDto GetMensagemSmsDtDr(DataRow dr)
        {
            var mensagem = new MensagemSmsDto();
            mensagem.CodMensagemSms = !string.IsNullOrEmpty(dr["codMensagemSms"].ToString()) ? Convert.ToDecimal(dr["codMensagemSms"]) : 0;
            mensagem.MensagemSmsStamp = dr["mensagemSmsStamp"].ToString()!.Trim();
            mensagem.TipoSituacao = dr["tipoSituacao"].ToString()!.Trim();
            mensagem.Mensagem = dr["mensagem"].ToString()!.Trim();
            mensagem.Qcriou = dr["qcriou"].ToString()!.Trim();
            mensagem.Qcdatahora = Convert.ToDateTime(dr["qcdatahora"]);
            mensagem.Qalterou = dr["qalterou"].ToString()!.Trim();
            mensagem.Qadatahora = Convert.ToDateTime(dr["qadatahora"]);
            return mensagem;
        }

        private async Task<PaginationResponse<List<MensagemSmsDto>>> ConvertToPaginationMensagemSmsDto(DAL.Repository.PaginationResponse<List<MensagemSms>> MensagemSms)
        {
            var data = GetConvertToMensagemSmsDto(MensagemSms.Data);

            var result = new PaginationResponse<List<MensagemSmsDto>>(MensagemSms.TotalCount, data, MensagemSms.CurrentPageNumber, MensagemSms.PageSize);

            return result;
        }
        
        private List<MensagemSmsDto> GetConvertToMensagemSmsDto(List<MensagemSms> mensagemSmsData)
        {
            var listMensagemSms = new List<MensagemSmsDto>();

            foreach (var mensagemSms in mensagemSmsData)
            {
                var mensagemSmsDto = GetMensagemSms(mensagemSms);
                listMensagemSms.Add(mensagemSmsDto);
            }
            return listMensagemSms;
        }

        private MensagemSmsDto GetMensagemSms(MensagemSms mensagem)
        {
            var mensagemSms = new MensagemSmsDto();
            mensagemSms.CodMensagemSms = mensagem.CodMensagemSms;
            mensagemSms.MensagemSmsStamp = mensagem.MensagemSmsStamp;
            mensagemSms.TipoSituacao = mensagem.TipoSituacao;
            mensagemSms.Mensagem = mensagem.Mensagem;
            mensagemSms.Qcriou = mensagem.Qcriou;
            mensagemSms.Qcdatahora = mensagem.Qcdatahora;
            mensagemSms.Qalterou = mensagem.Qalterou;
            mensagemSms.Qadatahora = mensagem.Qadatahora;


            return mensagemSms;
        }

        public async Task<MensagemSmsDto> Criar(MensagemSmsDto modelo)
        {
            try
            {
                modelo.MensagemSmsStamp = Pbl.Stamp().Trim();
                modelo.Qalterou = "";
                var mensagemSmsCriado = await _mensagemSmsRepository.Criar(_mapper.Map<MensagemSms>(modelo));
                if (string.IsNullOrEmpty(mensagemSmsCriado.MensagemSmsStamp))
                {
                    throw new TaskCanceledException("Nao foi possivel criar recen");
                }

                var query = await _mensagemSmsRepository.Consultar(u => u.MensagemSmsStamp == mensagemSmsCriado.MensagemSmsStamp);
                mensagemSmsCriado = query.First();

                return _mapper.Map<MensagemSmsDto>(mensagemSmsCriado);

            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(MensagemSmsDto modelo)
        {
            try
            {
                var mensagemSmsModelo = _mapper.Map<MensagemSms>(modelo);
                var mensagemSmsEncontrado = await _mensagemSmsRepository.Obter(u => u.MensagemSmsStamp == modelo.MensagemSmsStamp);
                if (mensagemSmsEncontrado == null)
                {
                    throw new TaskCanceledException("Recen nao existe");
                }
                #region Passarem de Parametro
                mensagemSmsEncontrado.CodMensagemSms = mensagemSmsModelo.CodMensagemSms;
                mensagemSmsEncontrado.TipoSituacao = mensagemSmsModelo.TipoSituacao;
                mensagemSmsEncontrado.Mensagem = mensagemSmsModelo.Mensagem;
                //mensagemSmsEncontrado.Qcriou = mensagemSmsModelo.Qcriou;
                //mensagemSmsEncontrado.Qcdatahora = mensagemSmsModelo.Qcdatahora;
                mensagemSmsEncontrado.Qalterou = mensagemSmsModelo.Qalterou;
                mensagemSmsEncontrado.Qadatahora = mensagemSmsModelo.Qadatahora;
                #endregion

                bool resposta = await _mensagemSmsRepository.Editar(mensagemSmsEncontrado);
                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel actualizar SMS");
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
                var mensagemSmsEncontrado = await _mensagemSmsRepository.Obter(u =>
                    u.MensagemSmsStamp == id.Trim());
                if (mensagemSmsEncontrado == null)
                {
                    throw new TaskCanceledException("SMS não existe");
                }

                bool resposta = await _mensagemSmsRepository.Eliminar(mensagemSmsEncontrado);

                if (!resposta)
                    throw new TaskCanceledException("Não foi possivel eliminar SMS");

                return resposta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> GetMaxCodigo()
        {
            int codlocalid = await _mensagemSmsRepository.Maxiomo("MensagemSms", "codMensagemSms", "");
            return codlocalid;
        }
    }
}
