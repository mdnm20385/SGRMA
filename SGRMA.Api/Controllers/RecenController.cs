using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize]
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

        [Authorize]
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

        [Authorize]
        [HttpGet]
        [Route("GetRecen")]
        public async Task<IActionResult> GetRecens(string nome, string cprm, string rol, int tipo)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Value = await _recenService.Lista(nome, cprm, rol, tipo);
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
        [Route("GetRecenceador")]
        public async Task<IActionResult> GetRecenceadors(string prov, DateTime dataInicio, DateTime dataFim)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                if (!string.IsNullOrEmpty(prov) && prov.Trim() != "undefined".Trim() )
                {
                    rsp.Status = true;
                    rsp.Value = await _recenService.GetRecenceador(prov, dataInicio, dataFim);
                }
                else
                {
                    return null;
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

        [Authorize]
        [HttpGet]
        [Route("GetRecenseadorBydesc")]
        public async Task<IActionResult> GetRecenseadorByNome(string nome, string tipo)
        {
            var rsp = string.Empty;
            try
            {
                rsp = await _recenService.GetRecenseadorByNome(nome,tipo);
            }
            catch
            {
                // ignored
            }

            return Ok(rsp);
        }

        [Authorize]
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

        [Authorize]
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

        [Authorize]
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
