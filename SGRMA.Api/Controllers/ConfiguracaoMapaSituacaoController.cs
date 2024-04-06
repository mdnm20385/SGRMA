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
    public class ConfiguracaoMapaSituacaoController : ControllerBase
    {
        private readonly IConfiguracaoMapaSituacaoService _configuracaoMapaSituacaoService;

        public ConfiguracaoMapaSituacaoController(IConfiguracaoMapaSituacaoService configuracaoMapaSituacaoService)
        {
            _configuracaoMapaSituacaoService = configuracaoMapaSituacaoService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<ConfiguracaoMapaSituacaoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _configuracaoMapaSituacaoService.Lista();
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
        [Route("GetConfig")]
        public async Task<IActionResult> GetConfigs(string descricao, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<ConfiguracaoMapaSituacaoDto>> rsp = null;
            try
            {
                rsp = await _configuracaoMapaSituacaoService.Lista(descricao, currentNumber, pagesize);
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
        [Route("GetCodigo")]
        public async Task<IActionResult> GetMaxCodigo()
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _configuracaoMapaSituacaoService.GetMaxCodigo();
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
        public async Task<IActionResult> Gravar([FromBody] ConfiguracaoMapaSituacaoDto config)
        {
            var rsp = new Response<ConfiguracaoMapaSituacaoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _configuracaoMapaSituacaoService.Criar(config);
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
        public async Task<IActionResult> Editar([FromBody] ConfiguracaoMapaSituacaoDto config)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _configuracaoMapaSituacaoService.Editar(config);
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
                rsp.Value = await _configuracaoMapaSituacaoService.Eliminar(id);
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
