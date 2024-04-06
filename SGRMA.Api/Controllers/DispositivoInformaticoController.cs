using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using SGRMA.BLL.Servico;
using Microsoft.AspNetCore.Authorization;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DispositivoInformaticoController : ControllerBase
    {
        private readonly IDispositivoInformaticoService _dispositivoIService;

        public DispositivoInformaticoController(IDispositivoInformaticoService dispositivoIService)
        {
            _dispositivoIService = dispositivoIService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<DispositivoInformaticoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dispositivoIService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo()
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dispositivoIService.GetMaxCodigo();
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
        [Route("GetIpAddress")]
        public async Task<IActionResult> GetIpAddresss()
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dispositivoIService.GetIpAddress();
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
        [Route("GetDispositivoInformatico")]
        public async Task<IActionResult> GetDispositivoInformaticos(string descricao)
        {
            var rsp = new Response<List<DispositivoInformaticoDto>>();
            try
            {
                rsp.Value = await _dispositivoIService.Lista(descricao);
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
        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] DispositivoInformaticoDto dispositivo)
        {
            var rsp = new Response<DispositivoInformaticoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dispositivoIService.Criar(dispositivo);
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
        public async Task<IActionResult> Editar([FromBody] DispositivoInformaticoDto dispositivo)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dispositivoIService.Editar(dispositivo);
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
                rsp.Value = await _dispositivoIService.Eliminar(id);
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
