using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using SGRMA.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProvController : ControllerBase
    {
        private readonly IProvService _provService;

        public ProvController(IProvService provService)
        {
            _provService = provService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<ProvDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _provService.Lista();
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
        [Route("GetProvByCprm")]
        public async Task<IActionResult> GetProvByCprms(string cprm)
        {
            var rsp = new Response<List<ProvDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _provService.GetProvByCprms(cprm);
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
        public async Task<IActionResult> GetMaxCodigo(string provchave)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _provService.GetMaxCodigo(provchave);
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
        [Route("GetProvByStamp")]
        public async Task<IActionResult> GetProvByStamp(string provchave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _provService.GetProvByStamp(provchave);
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
        [Route("GetProvchave")]
        public async Task<IActionResult> GetProvchaves(string prov)
        {
            //var rsp = new Response<string>();
            //try
            //{
            //    rsp.Status = true;
            //    rsp.Value = await _provService.GetProvchaves(prov);
            //}
            //catch (Exception ex)
            //{
            //    rsp.Status = false;
            //    rsp.Msg = ex.Message;
            //}

            //return Ok(rsp);

            var rsp = string.Empty;
            try
            {
                rsp = await _provService.GetProvchaves(prov);
            }
            catch (Exception ex)
            {
                //rsp.Status = false;
                //rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }

        [Authorize]
        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] ProvDto prov)
        {
            var rsp = new Response<ProvDto>();
            try
            {
                if (prov.Codprov > 11)
                {
                    rsp.Status = false;
                    rsp.Msg = "A província não pode ser maior que 12 por favor!";
                    return Ok(rsp);
                }
                rsp.Status = true;
                rsp.Value = await _provService.Criar(prov);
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
        public async Task<IActionResult> Editar([FromBody] ProvDto prov)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _provService.Editar(prov);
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
                rsp.Value = await _provService.Eliminar(id);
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
