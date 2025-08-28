using Microsoft.AspNetCore.Mvc;
using SGRMA.BLL.Servico.Interface;
using System.Threading.Tasks;
using System;
using SGRMA.Api.Utilitario;
using SGRMA.DTO;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using SGRMA.Model.AntigoSistema;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AntigoSistemaController : ControllerBase
    {
        private readonly IAntigoSistemaService _antigoSistemaService;

        public AntigoSistemaController(IAntigoSistemaService antigoSistemaService)
        {
            _antigoSistemaService = antigoSistemaService;
        }

        [Authorize]
        [HttpGet]
        [Route("GetAntigoSistema")]
        public async Task<IActionResult> GetDataAntigoSistema(string nimnome,string login, string bd)
        {
            var rsp = new Response<List<CadastroDto>>();
            try
            {
                
                rsp.Value = await _antigoSistemaService.GetDataAntigoSistema(nimnome, login, bd);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
                //if (ex.Message.Contains("Login failed for user"))
                //{
                //    await _antigoSistemaService.SetLoginAntigoSistema(login, bd);
                //}
                
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpGet]
        [Route("GetCadastroAntigoSistema")]
        public async Task<IActionResult> GetCadastroAntigoSistemas(string nim,string nome, string cprm, string login)
        {
            var rsp = new Response<CadastroSituacaoDto>();
            try
            {
                rsp.Value = await _antigoSistemaService.GetCadastroAntigoSistemas(nim,nome,cprm,login);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> GetLista(string login, string bd)
        {
            var rsp = new Response<List<Cadastro>>();
            try
            {
                rsp.Value = await _antigoSistemaService.Lista(login,bd);
                rsp.Status = true;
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
