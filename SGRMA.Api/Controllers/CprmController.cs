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
    public class CprmController : ControllerBase
    {
        private readonly ICprmService _cprmService;

        public CprmController(ICprmService cprmService)
        {
            _cprmService = cprmService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<CprmDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _cprmService.Lista();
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
                rsp.Value = await _cprmService.GetMaxCodigo();
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        //[Authorize]
        [HttpGet]
        [Route("GetCprm")]
        public async Task<IActionResult> GetCprms(string descricao)
        {
            Response<List<CprmDto>> rsp = new Response<List<CprmDto>>();
            try
            {
                rsp.Value = await _cprmService.Lista(descricao);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }

        //[Authorize]
        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] CprmDto cprm)
        {
            var rsp = new Response<CprmDto>();
            try
            {
                if (cprm.Codcprm>11)
                {
                    rsp.Status = false;
                    rsp.Msg = "Os CPRM's não pode ser maior que 11";
                    return Ok(rsp);
                }
                rsp.Status = true;
                rsp.Value = await _cprmService.Criar(cprm);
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
        public async Task<IActionResult> Editar([FromBody] CprmDto cprm)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _cprmService.Editar(cprm);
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
                rsp.Value = await _cprmService.Eliminar(id);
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
