using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SGRMA.Api.Utilitario;
using SGRMA.Api.Utilitario.Email;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using SGRMA.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SGRMA.IOC.Errors;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarController : ControllerBase
    {
        private readonly IUsuarService _usuarService;
        private readonly IEmailService _emailService;
        private EmailSettings _emailSettings;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsuarController(IUsuarService usuarService, IEmailService emailService, IOptions<EmailSettings> options, UserManager<ApplicationUser> userManager)
        {
            _usuarService = usuarService;
            _emailService = emailService;
            _userManager = userManager;
            _emailSettings = options.Value;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<UsuarDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.Lista();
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
                rsp.Value = await _usuarService.GetMaxCodigo();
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
        [Route("GetUsuar")]
        public async Task<IActionResult> GetUsuars(string nome)
        {
            var rsp = new Response<List<UsuarDto>>();
            try
            {
                rsp.Value = await _usuarService.GetUsuars(nome);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp!.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }



        [HttpPost]
        [Route("IniciarSessao")]
        public async Task<IActionResult> IniciarSessao([FromBody] LoginDto login)
        {
            var rsp = new Response<SessionDto>();
            try
            {
                var result = await _usuarService.ValidarCredenciais(login);
                var session = await _usuarService.ValidarCredenciais(login.Email, login.Senha);
                if (result == null)
                {
                    return Unauthorized(new ApiResponse(401));
                }
                if (result.Succeeded && session!=null)
                {
                    rsp.Status = true;
                    
                    var user = new ApplicationUser
                    {
                        Userchave = session.Userchave,
                        Email = login.Email,
                        Address = session.Cprm,
                        FirstName = session.NomeCompleto,
                        LastName = session.NomeCompleto
                    };
                    session.Token = _usuarService.CreateToken(user);
                    rsp.Value = session;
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
        [Route("GetUtilizadorByProv")]
        public async Task<IActionResult> GetUtilizadorByProvs(string descricao,bool drm)
        {
            var rsp = new Response<List<UsuarDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.GetUsuarByProv(descricao,drm);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }
        
        [HttpGet]
        [Route("GetUserByLogin")]
        public async Task<IActionResult> GetUserByLogins(string login)
        {
            var rsp = new Response<SessionDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.GetUserByLogins(login);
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
        [Route("GetDelegado")]
        public async Task<IActionResult> GetDelegados(string login)
        {
            var rsp = new Response<List<UsuarDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.GetDelegado(login);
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
        [Route("GetDelegadoByCprm")]
        public async Task<IActionResult> GetDelegadoByCprms(string cprm)
        {
            var rsp = new Response<List<UsuarDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.GetDelegadoByCprm(cprm);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpGet]
        [Route("Enviaremailsenha")]
        public async Task<IActionResult> Enviaremailrecuperarsenha(string nome,string login,string email)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;

                var senha= await _usuarService.Enviaremailrecuperarsenha(login);

                var mailrequest = new MailrequestDto();
                mailrequest.ToEmail = email.Trim();
                mailrequest.Subject = "Recuperação da senha de accesso no SGRM"; 
                mailrequest.Body = "Ola " + nome + " Esta solicitar a senha.\n A sua senha é: " + senha;
                var emailSettingsDto = new EmailSettingsDto();
                emailSettingsDto.Email = _emailSettings.Email;
                emailSettingsDto.Password = _emailSettings.Password;
                emailSettingsDto.Host = _emailSettings.Host;
                emailSettingsDto.Displayname = _emailSettings.Displayname;
                emailSettingsDto.Port = _emailSettings.Port;
                var result= await _emailService.SendEmailAsync(mailrequest, emailSettingsDto);

                rsp.Value = result;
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
        [Route("AssociarFuncaoUtilizador")]
        public async Task<IActionResult> AssociarFuncaoUtilizadors(string nome,string rol)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.AssociarFuncaoUtilizadors(nome,rol);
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
        [Route("Mudarsenha")]
        public async Task<IActionResult> Mudarsenhas(string login, string senhaActual, string novaSenha,string confirmarSenha)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.Mudarsenhas(login, senhaActual, novaSenha, confirmarSenha);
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
        [Route("GetActivarUtilizador")]
        public async Task<IActionResult> GetActivarUtilizadors(string userchave, string username)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.GetActivarUtilizadors(userchave, username);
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
        [Route("GetResetSenha")]
        public async Task<IActionResult> GetResetSenhas(string userchave)
        {
            var rsp = new Response<Usuar>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.GetResetSenhas(userchave);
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
        [Route("ResetSenha")]
        public async Task<IActionResult> ResetSenhas(string login, string antigaSenha, string novaSenha)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.ResetSenhas(login, antigaSenha, novaSenha);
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
        [Route("RemoverTelefone")]
        public async Task<IActionResult> RemoverTelefones(string telefonechave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.RemoverTelefone(telefonechave);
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
        [Route("RemoverEmail")]
        public async Task<IActionResult> RemoverEmails(string emailchave)
        {
            var rsp = new Response<string>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.RemoverEmail(emailchave);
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
        public async Task<IActionResult> Gravar([FromBody] UsuarDto usuar)
        {
            var rsp = new Response<UsuarDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.Criar(usuar);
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
        public async Task<IActionResult> Editar([FromBody] UsuarDto usuar)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _usuarService.Editar(usuar);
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
                rsp.Value = await _usuarService.Eliminar(id);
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
