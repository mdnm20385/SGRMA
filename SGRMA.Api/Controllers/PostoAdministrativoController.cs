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
    public class PostoAdministrativoController : ControllerBase
    {
        private readonly IPostoAdministrativoService _padService;

        public PostoAdministrativoController(IPostoAdministrativoService padService)
        {
            _padService = padService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<PadDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(string distchave)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.GetMaxCodigo(distchave.Trim());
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
        [Route("GetPadByStamp")]
        public async Task<IActionResult> GetPadByStamp(string padchave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.GetPadByStamps(padchave);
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
        [Route("GetPad/{id}")]
        public async Task<IActionResult> GetPads(string id)
        {
            var distchave = id;
            var rsp = new Response<List<PadDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.Lista(distchave);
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
        [Route("GetPadByDist")]
        public async Task<IActionResult> GetPadByDists(string distchave)
        {
            var rsp = new Response<List<PadDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.GetPadByDist(distchave);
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
        [Route("GetPadByDistDesc")]
        public async Task<IActionResult> GetPadByDistDescs(string dist)
        {
            var rsp = new Response<List<PadDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.GetPadByDistDesc(dist);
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
        [Route("GetPadchaveByPad")]
        public async Task<IActionResult> GetPadchaveByPads(string pad)
        {
            var rsp = string.Empty;
            try
            {
                rsp = await _padService.GetPadchaveByPad(pad);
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
        public async Task<IActionResult> Gravar([FromBody] PadDto pad)
        {
            var rsp = new Response<PadDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.Criar(pad);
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
        public async Task<IActionResult> Editar([FromBody] PadDto pad)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _padService.Editar(pad);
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
                rsp.Value = await _padService.Eliminar(id);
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
