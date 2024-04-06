using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControlarUtilizadorController : ControllerBase
    {
        private readonly IControlarUtilizadorService _controloService;

        public ControlarUtilizadorController(IControlarUtilizadorService controloService)
        {
            _controloService = controloService;
        }

        [Authorize]
        [HttpGet]
        [Route("GetControloList")]
        public async Task<IActionResult> GetControloLists()
        {
            var rsp = new Response<List<ControloDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloService.GetControlo();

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
        [Route("ControloUser")]
        public async Task<IActionResult> Lista(string prov, string user, string controlo, bool drm, string dataInicio,
            string dataFim)
        {
            
            var rsp = new Response<List<ControloDto>>();
            try
            {
                if (!string.IsNullOrEmpty(prov) && !string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(controlo) && dataInicio!= "Invalid date" && dataFim!= "Invalid date")
                {
                    rsp.Status = true;
                    rsp.Value = await _controloService.Lista(prov, user, controlo, drm, dataInicio, dataFim);
                    
                }
                else
                {
                    rsp= null;
                }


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
        [Route("GetManceboList")]
        public async Task<IActionResult> GetManceboLists(string userchave, string descricaoEvento, string contado, string data)

        {
            var rsp = new Response<List<ManceboDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloService.GetManceboListas(userchave, descricaoEvento, contado, data);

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
