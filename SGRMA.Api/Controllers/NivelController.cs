using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using Microsoft.AspNetCore.Authorization;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NivelController : ControllerBase
    {
        private readonly INivelService _nivelService;

        public NivelController(INivelService nivelService)
        {
            _nivelService = nivelService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<NivelDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _nivelService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(string codnivel)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _nivelService.GetMaxCodigo(codnivel);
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
        [Route("GetNivel")]
        public async Task<IActionResult> GetNivels(string descricao)
        {
            var rsp = new Response<List<NivelDto>>();
            try
            {
                rsp.Value = await _nivelService.Lista(descricao);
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
        [Route("GetNivelDesc")]
        public async Task<IActionResult> GetNivelDescs(string nivel)
        {
            var rsp = string.Empty;
            try
            {
                rsp = await _nivelService.GetNivelDesc(nivel);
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
        public async Task<IActionResult> Gravar([FromBody] NivelDto nivel)
        {
            var rsp = new Response<NivelDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _nivelService.Criar(nivel);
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
        public async Task<IActionResult> Editar([FromBody] NivelDto nivel)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _nivelService.Editar(nivel);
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
                rsp.Value = await _nivelService.Eliminar(id);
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
