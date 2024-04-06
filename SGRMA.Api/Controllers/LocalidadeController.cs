using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocalidadeController : ControllerBase
    {
        private readonly ILocalidService _localidService;

        public LocalidadeController(ILocalidService localidService)
        {
            _localidService = localidService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<LocalidDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _localidService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(string padchave)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _localidService.GetMaxCodigo(padchave.Trim());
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
        [Route("GetLocalid/{id}")]
        public async Task<IActionResult> GetLocalidade(string id)
        {
            var padchave = id;
            var rsp = new Response<List<LocalidDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _localidService.Lista(padchave);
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
        [Route("GetLocalidByPad")]
        public async Task<IActionResult> GetLocalidByPad(string padchave)
        {
            var rsp = new Response<List<LocalidDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _localidService.GetLocalidByPad(padchave);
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
        [Route("GetLocalidByPadDesc")]
        public async Task<IActionResult> GetLocalidByPadDescs(string pad)
        {
            var rsp = new Response<List<LocalidDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _localidService.GetLocalidByPadDesc(pad);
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
        [Route("GetLocalidchaveByLocal")]
        public async Task<IActionResult> GetLocalidchaveByLocals(string localid)
        {
            var rsp = string.Empty;
            try
            {
                rsp = await _localidService.GetLocalidchaveByLocal(localid);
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
        public async Task<IActionResult> Gravar([FromBody] LocalidDto localid)
        {
            var rsp = new Response<LocalidDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _localidService.Criar(localid);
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
        public async Task<IActionResult> Editar([FromBody] LocalidDto localid)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _localidService.Editar(localid);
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
                rsp.Value = await _localidService.Eliminar(id.Trim());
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
