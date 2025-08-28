using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using SGRMA.Model;

namespace SGRMA.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ManceboController : ControllerBase
    {
        private readonly IManceboService _manceboService;

        public ManceboController(IManceboService manceboService)
        {
            _manceboService = manceboService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.Lista();
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("CheckNumeroDocumento")]
        public async Task<IActionResult> CheckNumeroDocumentos(string numdoc)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.CheckNumeroDocumentos(numdoc);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RelatorioListaMancebosProntoClassificar")]
        public async Task<IActionResult> RelatorioListaMancebosProntoClassificars(string cprm, string sexo, string dataRecencInicio, string dataRecenFim, bool intervaloAnos)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RelatorioListaMancebosProntoClassificars(cprm, sexo, dataRecencInicio, dataRecenFim, intervaloAnos);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("EditalPcsPorDistrito")]
        public async Task<IActionResult> EditalPcsPorDistritos(string prov, string dist, string postoadmin, string localid, string sexo, string dataApresInicio, string dataApresFim, bool intervaloAnos)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {

                rsp.Status = true;
                rsp.Value = await _manceboService.EditalPcsPorDistrito(prov, dist, postoadmin, localid, sexo, dataApresInicio, dataApresFim, intervaloAnos);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("EditalPcsProvincia")]
        public async Task<IActionResult> EditalPcsProvincias(string prov, string sexo, string dataApresInicio, string dataApresFim, bool intervaloAnos)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {

                rsp.Status = true;
                rsp.Value = await _manceboService.EditalPcsProvincias(prov, sexo, dataApresInicio, dataApresFim, intervaloAnos);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RelatorioListaMancebosProntoIncorporar")]
        public async Task<IActionResult> RelatorioListaMancebosProntoIncorporars(string cprm, string sexo, string dataRecencInicio, string dataRecenFim, bool intervaloAnos)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RelatorioListaMancebosProntoIncorporars(cprm, sexo, dataRecencInicio, dataRecenFim, intervaloAnos);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("EditalIncorporacaoPorDistrito")]
        public async Task<IActionResult> EditalIncorporacaoPorDistritos(string cprm, string dist, string postoadmin, string localid, string sexo, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos, string turno, string nivelAcademico, string destino)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.EditalIncorporacaoPorDistritos(cprm, dist, postoadmin, localid, sexo, dataIncorpInicio, dataIncorpFim, intervaloAnos, turno, nivelAcademico, destino);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("EditalIncorporacaoPorProvincia")]
        public async Task<IActionResult> EditalIncorporacaoPorProvincias(string cprm, string sexo, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos, string turno, string nivelAcademico, string destino)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.EditalIncorporacaoPorProvincias(cprm, sexo, dataIncorpInicio, dataIncorpFim, intervaloAnos, turno, nivelAcademico, destino);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("EstatisticaIncorporacaoPorEspecialidade")]
        public async Task<IActionResult> EstatisticaIncorporacaoPorEspecialidades(string cprm, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.EstatisticaIncorporacaoPorEspecialidade(cprm, dataIncorpInicio, dataIncorpFim, intervaloAnos);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RelatorioListaMancebosInapto")]
        public async Task<IActionResult> RelatorioListaMancebosInaptos(string cprm, string sexo, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos)
        {
            var rsp = new Response<List<List<ManceboPcs>>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RelatorioListaMancebosInaptos(cprm, sexo, dataIncorpInicio, dataIncorpFim, intervaloAnos);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetMancebo")]
        public async Task<IActionResult> GetMancebo(string nimNome)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetMancebo(nimNome);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetMancs")]
        public async Task<IActionResult> GetManc(string nimNome, string login, string rol)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Value = await _manceboService.GetMancebos(nimNome, login, rol);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp!.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetRecrutaIncoporado")]
        public async Task<IActionResult> GetRecrutaIncoporados(string nimNome,string cprm)
        {
            Response<List<ManceboDto>> rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Value = await _manceboService.GetRecrutaIncoporados(nimNome,cprm);
                rsp.Status = true;

            }
            catch (Exception ex)
            {
                rsp!.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }


        [Authorize]
        [HttpGet]
        [Route("GetSituacao")]
        public async Task<IActionResult> GetSituacaos()
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetSituacao();
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetManceb")]
        public async Task<IActionResult> GetMancebo(long nim)
        {
            var rsp = new Response<ManceboDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetManceb(nim);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetControlarFirmPcsIntroduzida")]
        public async Task<IActionResult> GetControlarFirmPcsIntroduzidas(string prov, string dist, string pad, string localid, string situacao,
            DateTime dataInicio, DateTime dataFim)
        {

            var rsp = new Response<List<ManceboDto>>();
            try
            {
                if (!string.IsNullOrEmpty(situacao) && situacao.Trim() != "undefined".Trim())
                {
                    rsp.Status = true;
                    rsp.Value = await _manceboService.ControlarFirmPcsIntroduzida(prov, dist, pad, localid, situacao, dataInicio, dataFim);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                rsp!.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }
        [Authorize]
        [HttpGet]
        [Route("GetMarcarCompilidoRefratario")]
        public async Task<IActionResult> GetMarcarCompilidoRefratario(string prov, string tipoSituacao, DateTime dataInicio, DateTime dataFim)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Value = await _manceboService.GetMarcarCompilidoRefratario(prov, tipoSituacao, dataInicio, dataFim);
                rsp.Status = true;

            }
            catch (Exception ex)
            {
                rsp!.Msg = ex.Message;
                rsp.Status = false;
                return Ok(rsp);
            }
            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("MarcarCompilidoRefratario")]
        public async Task<IActionResult> MarcarCompilidoRefratarios(string prov, string tipoSituacao, DateTime dataInicio, DateTime dataFim)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.MarcarCompilidoRefratarios(prov, tipoSituacao, dataInicio, dataFim);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [Authorize]
        [HttpPost]
        [Route("DesmobilizarManc")]
        public async Task<IActionResult> DesmobilizarMancs([FromBody] ManceboDto mancebo)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.Desmobilizacao(mancebo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetDesmobilizado")]
        public async Task<IActionResult> GetDesmobilizados(string prov, string dist, string postoadmin, string localid, string orgao, string unidadeOrgao, string dataDesmInicio, string dataDesmFim, bool intervaloAnos)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetDesmobilizados(prov,dist,postoadmin,localid,orgao,unidadeOrgao,dataDesmInicio,dataDesmFim,intervaloAnos);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] ManceboDto mancebo)
        {
            var rsp = new Response<ManceboDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.Criar(mancebo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] ManceboDto mancebo)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.Editar(mancebo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpDelete]
        [Route("Eliminar/{id}")]
        public async Task<IActionResult> Eliminar(string id)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.Eliminar(id);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RemoverMancdoc")]
        public async Task<IActionResult> RemoverMancdocs(string mancdocchave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RemoverMancdoc(mancdocchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RemoverFormacao")]
        public async Task<IActionResult> RemoverFormacaos(string formacchave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RemoverFormacao(formacchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RemoverManclingua")]
        public async Task<IActionResult> RemoverManclinguas(string manclinguastamp)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RemoverManclingua(manclinguastamp);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [Authorize]
        [HttpGet]
        [Route("RemoverMancfam")]
        public async Task<IActionResult> RemoverMancfam(string mancfamchave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RemoverMancfam(mancfamchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RemoverConheTecnico")]
        public async Task<IActionResult> RemoverConheTecnicos(string conheTecnicochave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RemoverConheTecnico(conheTecnicochave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("RemoverConheDesportivo")]
        public async Task<IActionResult> RemoverConheDesportivos(string conheDesportivochave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.RemoverConheDesportivo(conheDesportivochave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetConvocacaoManceboPcs")]
        public async Task<IActionResult> GetConvocacaoManceboPcss(string prprov, string recprovchave, decimal codprprov, string prdist, string recdistchave, decimal codprdist, string prpadm, string recpadchave, decimal codprpadm, string prlocalid, string reclocalidchave, decimal codprlocalid, string sexo, bool ambosSexos, string dataNascInicio, string dataNascFim, bool intervaloAnos, string nivelAcademico, string curso)
        {

            var mancConvocacao = new ManceboConvocacaoDto();
            mancConvocacao.Prprov = prprov;
            mancConvocacao.Recprovchave = recprovchave;
            mancConvocacao.Codprprov = codprprov;
            mancConvocacao.Prdist = prdist;
            mancConvocacao.Recdistchave = recdistchave;
            mancConvocacao.Codprdist = codprdist;
            mancConvocacao.Prpadm = prpadm;
            mancConvocacao.Recpadchave = recpadchave;
            mancConvocacao.Codprpadm = codprpadm;
            mancConvocacao.Prlocalid = prlocalid;
            mancConvocacao.Reclocalidchave = reclocalidchave;
            mancConvocacao.Codprlocalid = codprlocalid;
            mancConvocacao.Sexo = sexo;
            mancConvocacao.AmbosSexos = ambosSexos;
            mancConvocacao.DataNascInicio = dataNascInicio;
            mancConvocacao.DataNascFim = dataNascFim;
            mancConvocacao.IntervaloAnos = intervaloAnos;
            mancConvocacao.NivelAcademico = nivelAcademico;
            mancConvocacao.Curso = curso;

            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.ConvocacaoManceboPcs(mancConvocacao);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);

        }


        [Authorize]
        [HttpPost]
        [Route("ConvocarManceboPcs")]
        public async Task<IActionResult> ConvocarManceboPcss(string prprov, string prdist, string prpadm, string prlocalid, string tipoconvocacao, DateTime dataApresentacao, string especialidade, string sessao, [FromBody] List<ManceboDto> mancebolist)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.ConvocarManceboPcs(prprov, prdist, prpadm, prlocalid, tipoconvocacao, dataApresentacao, especialidade, sessao, mancebolist);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetConvocacaoDirectaPcs")]
        public async Task<IActionResult> GetConvocacaoDirectaPcss(string nimNome)
        {
            var rsp = new Response<ManceboDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetConvocacaoDirectaPcs(nimNome);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpPost]
        [Route("ConvocacaoDirectaManceboPcs")]
        public async Task<IActionResult> ConvocacaoDirectaManceboPcss(string tipoconvocacao, DateTime dataApresentacao, string especialidade, string sessao, [FromBody] ManceboDto mancebo)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.ConvocacaoDirectaManceboPcs(tipoconvocacao, dataApresentacao, especialidade, sessao, mancebo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetConvocacaoManceboIncorporacao")]
        public async Task<IActionResult> GetConvocacaoManceboIncorporacaos(string prprov, string prdist, string prpadm, string prlocalid, string dataNascInicio, string dataNascFim, bool intervaloAnos, string nivelAcademico, string especialidade, string dataRealizPcsInicio, string dataRealizPcsFim, bool intervaloData)
        {
            var rsp = new Response<List<ConvocacaoIncorpDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetConvocacaoManceboIncorporacao(prprov, prdist, prpadm, prlocalid, dataNascInicio, dataNascFim, intervaloAnos, nivelAcademico, especialidade, dataRealizPcsInicio, dataRealizPcsFim, intervaloData);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpPost]
        [Route("GetConvocacaoIncorporacao")]
        public async Task<IActionResult> GetConvocacaoIncorporacaos([FromBody] ConvocacaoIncorpDto convocacaoIncorp)
        {
            var rsp = new Response<List<PicDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetConvocacaoIncorporacao(convocacaoIncorp);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpPost]
        [Route("ConvocacaoIncorporacaoMancebo")]
        public async Task<IActionResult> ConvocacaoIncorporacaoMancebos(string especialidade, string destino, string cib, string turno, string sessao, [FromBody] List<PicDto> picList)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.ConvocacaoIncorporacaoMancebo(especialidade, destino, cib, turno, sessao, picList);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [Authorize]
        [HttpGet]
        [Route("GetConvocacaoDirectaIncorporacao")]
        public async Task<IActionResult> GetConvocacaoDirectaIncorporacaos(string nimNome)
        {
            var rsp = new Response<ManceboDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetConvocacaoDirectaIncorporacao(nimNome);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpPost]
        [Route("ConvocacaoDirectaManceboIncorp")]
        public async Task<IActionResult> ConvocacaoDirectaManceboIncorps(string especialidade, string destino, string cib, string turno, string sessao, [FromBody] ManceboDto mancebo)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.ConvocacaoDirectaManceboIncorp(especialidade, destino, cib, turno, sessao, mancebo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("CancelarMancConvocado")]
        public async Task<IActionResult> CancelarMancConvocados(long nim, string sessao, string tipoConvocado)
        {

            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                if (tipoConvocado == "PCS")
                {
                    rsp.Value = await _manceboService.CancelarMancConvocadoPcs(nim, sessao);
                }
                else if (tipoConvocado == "Incorporacao")
                {
                    rsp.Value = await _manceboService.CancelarMancConvocadoIncorp(nim, sessao);
                }
                
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetIncorporarMancebo")]
        public async Task<IActionResult> GetIncorporarMancebos(string nimNome)
        {
            var rsp = new Response<ManceboDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetIncorporarMancebo(nimNome);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [Authorize]
        [HttpPost]
        [Route("IncorporarMancebo")]
        public async Task<IActionResult> IncorporarMancebos(string situacao, DateTime anoincorp, string centronstrucaobasica, string sessao, [FromBody] ManceboDto mancebo)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.IncorporarMancebo(situacao, anoincorp, centronstrucaobasica, sessao, mancebo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetManceboOcorrencia")]
        public async Task<IActionResult> GetManceboOcorrencias(string tipoocorrencia, string dataOcorrencia)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetManceboOcorrencia(tipoocorrencia, dataOcorrencia);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);


        }

        [Authorize]
        [HttpPost]
        [Route("AdiaramRecenseamento")]
        public async Task<IActionResult> AdiaramRecenseamentos([FromBody] List<ManceboDto> mancebo)
        {
            //var rsp = new Response<string>();
            //try
            //{
            //    rsp.Status = true;
            //    rsp.Value = await _manceboService.IncorporarMancebo(situacao, anoincorp, centronstrucaobasica, sessao, mancebo);
            //}
            //catch (Exception ex)
            //{
            //    rsp.Status = false;
            //    rsp.Msg = ex.Message;
            //}

            //return Ok(rsp);
            await Task.Delay(1);
            return Ok("");
        }


        [Authorize]
        [HttpGet]
        [Route("GetConvocadoPcs")]
        public async Task<IActionResult> GetConvocadoPcss(string prprov, string recprovchave, decimal codprprov, string prdist, string recdistchave, decimal codprdist, string prpadm, string recpadchave, decimal codprpadm, string prlocalid, string reclocalidchave, decimal codprlocalid, string sexo, bool ambosSexos, string dataNascInicio, string dataNascFim, bool intervaloAnos, string nivelAcademico, string curso)
        {

            var mancConvocacao = new ManceboConvocacaoDto();
            mancConvocacao.Prprov = prprov;
            mancConvocacao.Recprovchave = recprovchave;
            mancConvocacao.Codprprov = codprprov;
            mancConvocacao.Prdist = prdist;
            mancConvocacao.Recdistchave = recdistchave;
            mancConvocacao.Codprdist = codprdist;
            mancConvocacao.Prpadm = prpadm;
            mancConvocacao.Recpadchave = recpadchave;
            mancConvocacao.Codprpadm = codprpadm;
            mancConvocacao.Prlocalid = prlocalid;
            mancConvocacao.Reclocalidchave = reclocalidchave;
            mancConvocacao.Codprlocalid = codprlocalid;
            mancConvocacao.Sexo = sexo;
            mancConvocacao.AmbosSexos = ambosSexos;
            mancConvocacao.DataNascInicio = dataNascInicio;
            mancConvocacao.DataNascFim = dataNascFim;
            mancConvocacao.IntervaloAnos = intervaloAnos;
            mancConvocacao.NivelAcademico = nivelAcademico;
            mancConvocacao.Curso = curso;


            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetConvocadoPcs(mancConvocacao);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetControlIncorporacao")]
        public async Task<IActionResult> GetControlIncorporacaos(string prov, string turno, string sexo, string nivelAcademico, string dataIncorpInicio, string dataIncorpFim, bool intervaloAnos, string situacao)
        {

            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetControlIncorporacao(prov, turno, sexo, nivelAcademico, dataIncorpInicio, dataIncorpFim, intervaloAnos, situacao);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetManceboDeclaracao")]
        public async Task<IActionResult> GetManceboDeclaracaos(string nimNome)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Value = await _manceboService.GetManceboDeclaracao(nimNome);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }




        [Authorize]
        [HttpGet]
        [Route("GetMapaGrafico")]
        public async Task<IActionResult> GetMapaGraficos(string situacao, string tipoGraf, string dataInicio, string dataFim)
        {
            var rsp = new Response<List<ProvinciaDto>>();
            try
            {
                rsp.Value = await _manceboService.GetMapaGraficos(situacao, tipoGraf, dataInicio, dataFim);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


    }
}
