using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System.Threading.Tasks;
using System;
using DevExpress.CodeParser;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico;
using SGRMA.Model;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComputerInfoController : ControllerBase
    {
        private readonly IComputerInfoService _computerInfoService;

        public ComputerInfoController(IComputerInfoService computerInfoService)
        {
            _computerInfoService = computerInfoService;
        }

        //[Authorize]
        [HttpGet]
        [Route("Computer")]
        public async Task<IActionResult> Computers()
        {
            var rsp = new Response<ComputerInfoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _computerInfoService.GetComputerInfo();
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpGet]
        [Route("RegisterProtocolHandler")]
        public async Task<IActionResult> RegisterProtocolHandlers()
        {
            var rsp = new Response<ComputerInfoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _computerInfoService.RegisterProtocolHandler();
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpPost]
        [Route("MacAddressDisp")]
        public async Task<IActionResult> MacAddressDisps(ComputerInfoDto comp)
        {
            var rsp = new Response<MacAddressDispositivoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _computerInfoService.Criar(comp);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            rsp.Msg = rsp.Status ? "Mac address criado com sucesso." : "Não foi possivel criar mac address.";
            return Ok(rsp);

        }


        [HttpGet]
        [Route("GetMacadd")]
        public async Task<IActionResult> GetMac(string username)
        {
            var rsp = new Response<MacAddressDispositivoDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _computerInfoService.GetMac(username);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            
            rsp.Msg = rsp.Status ? rsp.Value?.MacAddress : "Não foi possivel criar mac address.";
            return Ok(rsp);

        }

        

    }
}
