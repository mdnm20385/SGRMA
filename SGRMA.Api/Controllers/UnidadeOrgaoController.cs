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
    public class UnidadeOrgaoController : ControllerBase
    {
        private readonly IUnidadeOrgaoService _unidadeOrgaoService;

        public UnidadeOrgaoController(IUnidadeOrgaoService unidadeOrgaoService)
        {
            _unidadeOrgaoService = unidadeOrgaoService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<UnidadeOrgaoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeOrgaoService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(string codUnidadeOrgao)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeOrgaoService.GetMaxCodigo(codUnidadeOrgao);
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
        [Route("GetUnidadeOrgaoByUnidade")]
        public async Task<IActionResult> GetUnidadeOrgaoByUnidades(string orgaoStamp)
        {
            var rsp = new Response<List<UnidadeOrgaoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeOrgaoService.GetUnidadeOrgaoByUnidade(orgaoStamp);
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
        [Route("GetUnidadeOrgao")]
        public async Task<IActionResult> GetUnidadeOrgaos(string descricao,string orgaoStamp)
        {
            var rsp = new Response<List<UnidadeOrgaoDto>>();
            try
            {
                rsp.Value = await _unidadeOrgaoService.Lista(descricao, orgaoStamp.Trim());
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
        public async Task<IActionResult> Gravar([FromBody] UnidadeOrgaoDto unidadeOrgao)
        {
            var rsp = new Response<UnidadeOrgaoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeOrgaoService.Criar(unidadeOrgao);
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
        public async Task<IActionResult> Editar([FromBody] UnidadeOrgaoDto unidadeOrgao)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeOrgaoService.Editar(unidadeOrgao);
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
                rsp.Value = await _unidadeOrgaoService.Eliminar(id.Trim());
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
