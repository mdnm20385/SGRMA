using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecenController : ControllerBase
    {
        private readonly IRecenService _recenService;


        public RecenController(IRecenService recenService)
        {
            _recenService = recenService;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.Lista();
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        
        [HttpGet]
        [Route("GetCodigo")]
        public async Task<IActionResult> GetMaxCodigo(int tipo)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.GetMaxCodigo(tipo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [HttpGet]
        [Route("GetRecen")]
        public async Task<IActionResult> GetRecens(string nome,int tipo, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<RecenDto>> rsp = null;
            try
            {
                rsp = await _recenService.Lista(nome, tipo,currentNumber,pagesize);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                if (rsp!=null)
                {
                    rsp.Status = false;
                    rsp.Msg = ex.Message;
                }
                else
                {
                     rsp = new BLL.Servico.PaginationResponse<List<RecenDto>>(0,null,0,0)
                     {
                         Status = false,
                         Msg = ex.Message
                     };
                }
                
            }
            return Ok(rsp);
        }

        [HttpGet]
        [Route("GetRecenceador")]
        public async Task<IActionResult> GetRecenceadors(string prov, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize)
        {

            BLL.Servico.PaginationResponse<List<RecenDto>> rsp = null;
            try
            {
                if (!string.IsNullOrEmpty(prov) && prov.Trim() != "undefined".Trim() )
                    //                            && !string.IsNullOrEmpty(dataInicio) &&
                    //dataInicio.Trim() != "Invalid date".Trim() && !string.IsNullOrEmpty(dataFim) && dataFim.Trim() != "Invalid date".Trim())
                {
                    rsp = await _recenService.GetRecenceador(prov, dataInicio, dataFim, currentNumber, pagesize);
                    rsp.Status = true;
                }

            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [HttpGet]
        [Route("GetRecenceadoractivo")]
        public async Task<IActionResult> GetRecenceadorActivo(string cprm,string recenNome, int opcao)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.GetRecenceadorActivo(cprm,recenNome,opcao);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpGet]
        [Route("GetRecenseadorBydesc")]
        public async Task<IActionResult> GetRecenseadorByNome(string nome)
        {
            var rsp = string.Empty;
            try
            {
                rsp = await _recenService.GetRecenseadorByNome(nome);
            }
            catch
            {
                // ignored
            }

            return Ok(rsp);
        }


        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] RecenDto recen)
        {
            var rsp = new Response<RecenDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.Criar(recen);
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
        public async Task<IActionResult> Editar([FromBody] RecenDto recen)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.Editar(recen);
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
                rsp.Value = await _recenService.Eliminar(id);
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
