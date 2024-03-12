using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using SGRMA.BLL.Servico;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManceboController : ControllerBase
    {
        private readonly IManceboService _manceboService;

        public ManceboController(IManceboService manceboService)
        {
            _manceboService = manceboService;
        }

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

        [HttpGet]
        [Route("CheckNumeroDocumento")]
        public async Task<IActionResult> CheckNumeroDocumentos(string numdoc)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                var test= await _manceboService.CheckNumeroDocumentos(numdoc);
                rsp.Value = await _manceboService.CheckNumeroDocumentos(numdoc);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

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

        [HttpGet]
        [Route("GetMancs")]
        public async Task<IActionResult> GetManc(string nimNome, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<ManceboDto>> rsp = null;
            try
            {
                rsp = await _manceboService.GetMancebos(nimNome, currentNumber, pagesize);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp!.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }


        [HttpGet]
        [Route("GetRecrutaIncoporado")]
        public async Task<IActionResult> GetRecrutaIncoporados(string nimNome, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<ManceboDto>> rsp = null;
            try
            {
               var result= await _manceboService.GetRecrutaIncoporados(nimNome, currentNumber, pagesize);
                if (result.Data.Count==0)
                {
                    rsp = result;
                    rsp.Msg = "Não foi encontrado nenhum mancebo";
                    rsp.Status = false;
                }
                else
                {
                    rsp = result;
                    rsp.Status = true;
                }
                
            }
            catch (Exception ex)
            {
                rsp!.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp); 
        }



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


        [HttpGet]
        [Route("GetControlarFirmPcsIntroduzida")]
        public async Task<IActionResult> GetControlarFirmPcsIntroduzidas(string prov, string dist, string pad,string localid,string situacao,
            DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize)
        {

            BLL.Servico.PaginationResponse<List<ManceboDto>> rsp = null;
            try
            {
                if (!string.IsNullOrEmpty(situacao) && situacao.Trim() != "undefined".Trim() )
                                                    //&& !string.IsNullOrEmpty(dataInicio) && dataInicio.Trim() != "Invalid date".Trim() && !string.IsNullOrEmpty(dataFim) && dataFim.Trim() != "Invalid date".Trim())
                {
                    rsp = await _manceboService.ControlarFirmPcsIntroduzida(prov, dist, pad, localid, situacao, dataInicio, dataFim, currentNumber, pagesize);
                    rsp.Status = true;
                }
            }
            catch (Exception ex)
            {
                rsp!.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp); 
        }

        [HttpGet]
        [Route("GetMarcarCompilidoRefratario")]
        public async Task<IActionResult> GetMarcarCompilidoRefratario(string prov,string tipoSituacao, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<ManceboDto>> rsp = null;
            try
            {

                if (!string.IsNullOrEmpty(prov) && prov.Trim() != "undefined".Trim() && !string.IsNullOrEmpty(tipoSituacao) && tipoSituacao.Trim() != "undefined".Trim())
                    //&& 
                    //!string.IsNullOrEmpty(dataInicio) && dataInicio.Trim() != "Invalid date".Trim() && !string.IsNullOrEmpty(dataFim) && dataFim.Trim() != "Invalid date".Trim())
                {
                    rsp = await _manceboService.GetMarcarCompilidoRefratario(prov, tipoSituacao, dataInicio, dataFim, currentNumber, pagesize);
                    rsp.Status = true;
                }
                return Ok(rsp);
            }
            catch (Exception ex)
            {
                rsp!.Msg = ex.Message;
                rsp.Status = false;
                return Ok(rsp);
            }
            
        }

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

        [HttpGet]
        [Route("GetConvocacaoManceboPcs")]
        public async Task<IActionResult> GetConvocacaoManceboPcss(string prprov, string recprovchave, decimal codprprov, string prdist, string recdistchave, decimal codprdist, string prpadm, string recpadchave, decimal codprpadm, string prlocalid, string reclocalidchave, decimal codprlocalid, string sexo, bool ambosSexos, DateTime dataNascInicio, DateTime dataNascFim, bool intervaloAnos, string nivelAcademico, string curso, int currentNumber, int pagesize)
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

            //BLL.Servico.PaginationResponse<List<ManceboDto>> rsp = null;
            //try
            //{
            //    var result = await _manceboService.ConvocacaoManceboPcs(mancConvocacao, currentNumber, pagesize);
            //    if (result.Data.Count == 0)
            //    {
            //        rsp = result;
            //        rsp.Msg = "Não foi encontrado nenhum mancebo";
            //        rsp.Status = false;
            //    }
            //    else
            //    {
            //        rsp = result;
            //        rsp.Status = true;
            //    }

            //}
            //catch (Exception ex)
            //{
            //    rsp.Status = false;
            //    rsp.Msg = ex.Message;
            //}
            //return Ok(rsp);


        }

        /*[HttpGet]
        [Route("GetConvocacaoManceboPcs")]
        public async Task<IActionResult> GetConvocacaoManceboPcss(string prprov, string recprovchave, decimal codprprov, string prdist, string recdistchave, decimal codprdist, string prpadm, string recpadchave, decimal codprpadm, string prlocalid, string reclocalidchave, decimal codprlocalid, string sexo, bool ambosSexos, DateTime dataNascInicio, DateTime dataNascFim, bool intervaloAnos, string nivelAcademico, string curso)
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
        }*/



        [HttpPost]
        [Route("ConvocarManceboPcs")]
        public async Task<IActionResult> ConvocarManceboPcss(string prprov, string prdist, string prpadm, string prlocalid,string tipoconvocacao, DateTime dataApresentacao,string especialidade,string sessao, [FromBody] List<ManceboDto> mancebolist)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.ConvocarManceboPcs( prprov, prdist,prpadm,prlocalid, tipoconvocacao, dataApresentacao, especialidade, sessao, mancebolist);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        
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

        [HttpGet]
        [Route("GetConvocacaoManceboIncorporacao")]
        public async Task<IActionResult> GetConvocacaoManceboIncorporacaos(string prprov,string prdist,string prpadm, string prlocalid, DateTime dataNascInicio, DateTime dataNascFim,bool intervaloAnos,string nivelAcademico,string especialidade,DateTime dataRealizPcsInicio, DateTime dataRealizPcsFim,bool intervaloData)
        {
            var rsp = new Response<List<ConvocacaoIncorpDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetConvocacaoManceboIncorporacao(prprov,prdist,prpadm,prlocalid,dataNascInicio,dataNascFim,intervaloAnos,nivelAcademico,especialidade,dataRealizPcsInicio,dataRealizPcsFim,intervaloData);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        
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

        
        [HttpPost]
        [Route("ConvocacaoIncorporacaoMancebo")]
        public async Task<IActionResult> ConvocacaoIncorporacaoMancebos(string especialidade, string destino, string cib, string turno,string sessao, [FromBody] List<PicDto> picList)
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

        
        [HttpGet]
        [Route("GetManceboOcorrencia")]
        public async Task<IActionResult> GetManceboOcorrencias(string tipoocorrencia)
        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetManceboOcorrencia(tipoocorrencia);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);


        }

        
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

        

            [HttpGet]
        [Route("GetConvocadoPcs")]
        public async Task<IActionResult> GetConvocadoPcss(string prprov, string recprovchave, decimal codprprov, string prdist, string recdistchave, decimal codprdist, string prpadm, string recpadchave, decimal codprpadm, string prlocalid, string reclocalidchave, decimal codprlocalid, string sexo, bool ambosSexos, DateTime dataNascInicio, DateTime dataNascFim, bool intervaloAnos, string nivelAcademico, string curso, int currentNumber, int pagesize)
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

        [HttpGet]
        [Route("GetControlIncorporacao")]
        public async Task<IActionResult> GetControlIncorporacaos(string prov, string turno, string sexo, string nivelAcademico, DateTime dataIncorpInicio, DateTime dataIncorpFim, bool intervaloAnos, string situacao)
        {

            var rsp = new Response<List<ManceboDto>>();
            try
            {
                if (string.IsNullOrEmpty(prov))
                {
                    rsp.Msg = "O CPRM não pode estar vazio".Trim();
                    rsp.Value = null;
                    return Ok(rsp);
                }

                if (string.IsNullOrEmpty(situacao))
                {
                    rsp.Msg = "A situação não pode estar vazia".Trim();
                    rsp.Value = null;
                    return Ok(rsp);
                }

                if (string.IsNullOrEmpty(turno))
                {
                    rsp.Msg = "O turno não pode estar vazio".Trim();
                    rsp.Value = null;
                    return Ok(rsp);
                }

                if (string.IsNullOrEmpty(sexo))
                {
                    rsp.Msg = "O sexo não pode estar vazio".Trim();
                    rsp.Value = null;
                    return Ok(rsp);
                }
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

        [HttpGet]
        [Route("GetManceboDeclaracao")]
        public async Task<IActionResult> GetManceboDeclaracaos(string nimNome)
        {
            var rsp = new Response<ManceboDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _manceboService.GetManceboDeclaracao(nimNome);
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
