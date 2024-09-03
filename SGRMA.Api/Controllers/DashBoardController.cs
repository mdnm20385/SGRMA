using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashBoardController : ControllerBase
    {
        private readonly IDashBoardService _dashBoardService;

        public DashBoardController(IDashBoardService dashBoardService)
        {
            _dashBoardService = dashBoardService;
        }

        [Authorize]
        [HttpGet]
        [Route("Resumo")]
        public async Task<IActionResult> Resumo()
        {
            var rsp = new Response<DashBoardDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.Resumo();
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
        [Route("GetSituacaoManceboUser")]
        public async Task<IActionResult> GetSituacaoManceboUsers(string login)
        {
            var rsp = new Response<DashBoardDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetSituacaoManceboUsers(login);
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
        [Route("GetMapaSituacaoManceboUser")]
        public async Task<IActionResult> GetMapaSituacaoManceboUsers(string login)
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboUsers(login);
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
        [Route("GetSituacaoManceboAdmin")]
        public async Task<IActionResult> GetSituacaoManceboAdmins()
        {
            var rsp = new Response<DashBoardDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetSituacaoManceboAdmins();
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
        [Route("GetMapaSituacaoManceboPcAdmin")]
        public async Task<IActionResult> GetMapaSituacaoManceboPcAdmins()
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboPcAdmins();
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
        [Route("GetMapaSituacaoManceboPcsAdmin")]
        public async Task<IActionResult> GetMapaSituacaoManceboPcsAdmins()
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboPcsAdmin();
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
        [Route("GetMapaSituacaoManceboFirmPcsAdmin")]
        public async Task<IActionResult> GetMapaSituacaoManceboFirmPcsAdmins()
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboFirmPcsAdmin();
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
        [Route("GetSituacaoManceboDelegado")]
        public async Task<IActionResult> GetSituacaoManceboDelegados(string cprm)
        {
            var rsp = new Response<DashBoardDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetSituacaoManceboDelegados(cprm);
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
        [Route("GetMapaSituacaoManceboDelegado")]
        public async Task<IActionResult> GetMapaSituacaoManceboDelegados(string cprm)
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboDelegado(cprm);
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
        [Route("GetSituacaoManceboReserva")]
        public async Task<IActionResult> GetSituacaoManceboReservas(string cprm)
        {
            var rsp = new Response<DashBoardDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetSituacaoManceboReservas(cprm);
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
        [Route("GetMapaSituacaoManceboReserva")]
        public async Task<IActionResult> GetMapaSituacaoManceboReservas(string cprm)
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboReservas(cprm);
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
        [Route("GetSituacaoManceboRh")]
        public async Task<IActionResult> GetSituacaoManceboRhs()
        {
            var rsp = new Response<DashBoardDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetSituacaoManceboRh();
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
        [Route("GetMapaSituacaoManceboRh")]
        public async Task<IActionResult> GetMapaSituacaoManceboRh()
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboRh();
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
