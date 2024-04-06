using Microsoft.AspNetCore.Mvc;
using SGRMA.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using Microsoft.AspNetCore.Authorization;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControloUserFormularioController : ControllerBase
    {
        private readonly IControloUserFormularioService _controloUserService;

        public ControloUserFormularioController(IControloUserFormularioService controloUserService)
        {
            _controloUserService = controloUserService;
        }


        [Authorize]
        [HttpGet]
        [Route("GetControloUserForm")]
        public async Task<IActionResult> GetControloUserFormulario(string username,string login, DateTime dataInicio, DateTime dataFim)
        {
            var rsp = new Response<List<ControloUserFormularioDto>>();
            try
            {
                if (!string.IsNullOrEmpty(username) && username.Trim() != "undefined".Trim() && !string.IsNullOrEmpty(login) && login.Trim() != "undefined".Trim() )
                {
                    rsp.Status = true;
                    rsp.Value = await _controloUserService.GetControloUserFormulario(username,login, dataInicio, dataFim);
                    
                }
                else
                {
                    return null;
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
        [Route("AddControlUserForm")]
        public async Task<IActionResult> AddControlUserForms(string nomeUtilizador, string cprm, string login, string userchave, string inicioSessao, string fechoSessao, string abrirFormNormal, string fecharFormNormal, string textFormulario, string form, string text, string inicio, string fecho)
        {
            var rsp = new Response<ControloUserFormularioDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloUserService.AddControlUserForms(nomeUtilizador,  cprm,  login,  userchave,  inicioSessao,  fechoSessao,  abrirFormNormal,  fecharFormNormal,
                     textFormulario,  form,  text,  inicio,  fecho);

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
        [Route("CloseControlUserForm")]
        public async Task<IActionResult> CloseControlUserForms(string nomeUtilizador, string cprm, string login, string userchave, string inicioSessao, string fechoSessao, string abrirFormNormal, string fecharFormNormal, string textFormulario, string form, string text, string inicio, string fecho)
        {
            var rsp = new Response<ControloUserFormularioDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloUserService.AddControlUserForms(nomeUtilizador, cprm, login, userchave, inicioSessao, fechoSessao, abrirFormNormal, fecharFormNormal,
                    textFormulario, form, text, inicio, fecho);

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
