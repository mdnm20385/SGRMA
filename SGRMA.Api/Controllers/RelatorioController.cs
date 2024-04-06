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
    public class RelatorioController : ControllerBase
    {
        private readonly IRelatorioService _relatorioService;

        public RelatorioController(IRelatorioService relatorioService)
        {
            _relatorioService = relatorioService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<RelatorioDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _relatorioService.Lista();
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
        [Route("EditalPCSPorProvincia")]
        public async Task<IActionResult> EditalPcsPorProvincias(string prov,string sexo,string reportName)
        {
            var rsp = new Response<List<RelatorioDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _relatorioService.EditalPcsPorProvincia(prov,sexo, reportName);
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
        [Route("EditalIncorporacaoPorProvincia")]
        public async Task<IActionResult> EditalIncorporacaoPorProvincias(string prov, string sexo,string reportName,string turno)
        {
            var rsp = new Response<List<RelatorioDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _relatorioService.EditalIncorporacaoPorProvincia(prov,sexo, reportName, turno);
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
        [Route("GetRelatorioByContador")]
        public async Task<IActionResult> GetRelatorioByContadors(int contador)
        {
            var rsp = new Response<List<RelatorioDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _relatorioService.GetRelatorioByContador(contador);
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
