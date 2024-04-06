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
    public class TipoGraficoSituacaoController : ControllerBase
    {
        private readonly ITipoGraficoSituacaoService _tipoGraficoSituacaoService;

        public TipoGraficoSituacaoController(ITipoGraficoSituacaoService tipoGraficoSituacaoService)
        {
            _tipoGraficoSituacaoService = tipoGraficoSituacaoService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<TipoGraficoSituacaoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _tipoGraficoSituacaoService.Lista();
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
                rsp.Value = await _tipoGraficoSituacaoService.GetMaxCodigo();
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
        [Route("GetTipoGrafico")]
        public async Task<IActionResult> GetTipoGraficoSituacao(string descricao)
        {
            var rsp = new Response<List<TipoGraficoSituacaoDto>>();
            try
            {
                rsp.Value = await _tipoGraficoSituacaoService.Lista(descricao);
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
        public async Task<IActionResult> Gravar([FromBody] TipoGraficoSituacaoDto tipo)
        {
            var rsp = new Response<TipoGraficoSituacaoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _tipoGraficoSituacaoService.Criar(tipo);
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
        public async Task<IActionResult> Editar([FromBody] TipoGraficoSituacaoDto tipo)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _tipoGraficoSituacaoService.Editar(tipo);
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
                rsp.Value = await _tipoGraficoSituacaoService.Eliminar(id);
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
