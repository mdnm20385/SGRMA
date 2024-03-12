using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistritoController : ControllerBase
    {
        private readonly IDistritoService _distService;

        public DistritoController(IDistritoService distService)
        {
            _distService = distService;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<DistritoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(string provchave)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.GetMaxCodigo(provchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }
        [HttpGet]
        [Route("GetDistByStamp")]
        public async Task<IActionResult> GetDistByStamp(string distchave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.GetDistByStamp(distchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpGet]
        [Route("GetDist/{id}")]
        public async Task<IActionResult> Lista(string id)
        {
            var provchave = id;
            var rsp = new Response<List<DistritoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.Lista(provchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }
        [HttpGet]
        [Route("GetDistByProv")]
        public async Task<IActionResult> GetDistByProvs(string provchave)
        {
            var rsp = new Response<List<DistritoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.GetDistByProv(provchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp); 
        }

        [HttpGet]
        [Route("GetDistByProvDesc")]
        public async Task<IActionResult> GetDistByProvDescs(string prov)
        {
            var rsp = new Response<List<DistritoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.GetDistByProvDesc(prov);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp); 
        }


        //[HttpGet]
        //[Route("GetDistchave")]
        //public async Task<IActionResult> GetDistchaves(string prov)
        //{
        //    var rsp = new Response<string>();
        //    try
        //    {
        //        rsp.Status = true;
        //        rsp.Msg = @"Teste";
        //        rsp.Value = await _distService.GetDistchave(prov);
        //    }
        //    catch (Exception ex)
        //    {
        //        rsp.Status = false;
        //        rsp.Msg = ex.Message;
        //    }
        //    return Ok(rsp);
        //}

        [HttpGet]
        [Route("GetDistchave")]
        public async Task<IActionResult> GetDistchaves(string dist)
        {
            //var rsp = new Response<string>();
            var rsp=string.Empty;
            try
            {
                //rsp.Status = true;
                rsp = await _distService.GetDistchave(dist);
            }
            catch (Exception ex)
            {
                //rsp.Status = false;
                //rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] DistritoDto dist)
        {
            var rsp = new Response<DistritoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.Criar(dist);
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
        public async Task<IActionResult> Editar([FromBody] DistritoDto dist)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _distService.Editar(dist);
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
                rsp.Value = await _distService.Eliminar(id.Trim());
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
