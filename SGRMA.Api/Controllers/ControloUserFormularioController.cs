using Microsoft.AspNetCore.Mvc;
using SGRMA.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using Microsoft.AspNetCore.Authorization;
using DevExpress.Xpo;
using SGRMA.Model;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControloUserFormularioController : ControllerBase
    {
        private readonly IControloUserFormularioService _controloUserService;
        private readonly IControloUserSistemaService _controloUserSistService;
        

        public ControloUserFormularioController(IControloUserFormularioService controloUserService, IControloUserSistemaService controloUserSistService)
        {
            _controloUserService = controloUserService;
            _controloUserSistService = controloUserSistService;
        }


        [Authorize]
        [HttpGet]
        [Route("GetControloUserForm")]
        public async Task<IActionResult> GetControloUserFormulario(string username,string login, DateTime dataInicio, DateTime dataFim,bool intervaloAnos)
        {
            var rsp = new Response<List<ControloUserFormularioDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloUserService.GetControloUserFormulario(username, login, dataInicio, dataFim, intervaloAnos);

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

                var cont = await ControloUserSist(userchave);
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



        private async Task<ControloUserSistemaDto> ControloUserSist(string userchave)
        {
            var controloUserSistemaDto = new ControloUserSistemaDto();

            var getCont = await _controloUserSistService.GetControloUserSist(userchave);
            if (getCont != null)
            {
                controloUserSistemaDto.DataFim = DateTime.Now;
                controloUserSistemaDto.HoraFim = DateTime.Now.ToString("HH:mm:ss"); 
                controloUserSistemaDto.ContadorSaida += 1;
                controloUserSistemaDto.Userchave = userchave;
                await _controloUserSistService.Update(controloUserSistemaDto, "out");
            }

            return controloUserSistemaDto;
        }
    }
}
