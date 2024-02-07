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
    public class PaisController : ControllerBase
    {
        private readonly IPaisService _paisService;

        public PaisController(IPaisService paisService)
        {
            _paisService = paisService;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<PaisesDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _paisService.Lista();
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [HttpGet]
        [Route("GetPais")]
        public async Task<IActionResult> GetPaiss(string descricao, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<PaisesDto>> rsp = null;
            try
            {
                rsp = await _paisService.Lista(descricao, currentNumber, pagesize);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpGet]
        [Route("GetPaischave")]
        public async Task<IActionResult> GetPaischaves(string pais)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _paisService.GetPaischave(pais);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpGet]
        [Route("GetPaischaves")]
        public async Task<IActionResult> GetPaischavess(string pais)
        {
            var rsp = string.Empty;
            try
            {
                rsp = await _paisService.GetPaischave(pais);
            }
            catch (Exception ex)
            {
                rsp = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] PaisesDto pais)
        {
            var rsp = new Response<PaisesDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _paisService.Criar(pais);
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
        public async Task<IActionResult> Editar([FromBody] PaisesDto pais)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _paisService.Editar(pais);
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
                rsp.Value = await _paisService.Eliminar(id.Trim());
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
