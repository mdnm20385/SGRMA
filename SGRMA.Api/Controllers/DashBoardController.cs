using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System;
using System.Threading.Tasks;
using DevExpress.DataAccess.Native.DataFederation.QueryBuilder;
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
        [Route("GetMapaSituacaoManceboAdmin")]
        public async Task<IActionResult> GetMapaSituacaoManceboAdmins()
        {
            var rsp = new Response<List<DashBoardDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _dashBoardService.GetMapaSituacaoManceboAdmins();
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
