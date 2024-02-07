using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SGRMA.Api.Utilitario;
using SGRMA.Api.Utilitario.Email;
using SGRMA.BLL.Servico;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarController : ControllerBase
    {
        private readonly IUsuarService _usuarService;
        private readonly IEmailService _emailService;
        private EmailSettings _emailSettings;

        public UsuarController(IUsuarService usuarService, IEmailService emailService, IOptions<EmailSettings> options)
        {
            _usuarService = usuarService;
            _emailService = emailService;
            _emailSettings = options.Value;
        }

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

        [HttpGet]
        [Route("GetUsuar")]
        public async Task<IActionResult> GetUsuars(string nome, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<UsuarDto>> rsp = null;
            try
            {
                rsp = await _usuarService.GetUsuars(nome, currentNumber, pagesize);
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
                rsp.Status = true;
                rsp.Value = await _usuarService.ValidarCredenciais(login.Email, login.Senha);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }
        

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


        [HttpDelete]
        [Route("Eliminar/{id}")]
        //[HttpDelete("{*id}")]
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
