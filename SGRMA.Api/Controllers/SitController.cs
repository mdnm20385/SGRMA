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
    public class SitController : ControllerBase
    {
        private readonly ISitService _sitService;

        public SitController(ISitService sitService)
        {
            _sitService = sitService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<SitDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(int tabela)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.GetMaxCodigo(tabela);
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
        [Route("GetSitByTable")]
        public async Task<IActionResult> GetSitByTables(int tabela)
        {
            var rsp = new Response<List<SitDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.GetSitByTables(tabela);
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
        [Route("GetSitDescChave")]
        public async Task<IActionResult> GetSitDescChaves(string desc)
        {
            var rsp = string.Empty;
            try
            {
                rsp = await _sitService.GetSitDescChave(desc);
            }
            catch
            {
                // ignored
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetSitDesmobilizado")]
        public async Task<IActionResult> GetSitDesmobilizados()
        {
            var rsp = new Response<List<SitDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.GetSitDesmobilizados();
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
        [Route("GetSit")]
        public async Task<IActionResult> GetSits(string descricao,int tabela)
        {
            var rsp = new Response<List<SitDto>>();
            try
            {
                rsp.Value = await _sitService.Lista(descricao, tabela);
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
        public async Task<IActionResult> Gravar([FromBody] SitDto sit)
        {
            var rsp = new Response<SitDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.Criar(sit);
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
        public async Task<IActionResult> Editar([FromBody] SitDto sit)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.Editar(sit);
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
                rsp.Value = await _sitService.Eliminar(id);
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
        [Route("GetSitl")]
        public async Task<IActionResult> GetSitls()
        {
            var rsp = new Response<List<SitlDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.GetSitl();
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
        [Route("GetSituacao")]
        public async Task<IActionResult> GetSituacaos()
        {
            var rsp = new Response<List<SitDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _sitService.GetSituacao();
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
