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
    public class ControloUserSistemaController : ControllerBase
    {
        private readonly IControloUserSistemaService _controloUserSistemaService;
        private readonly IUsuarService _usuarService;

        public ControloUserSistemaController(IControloUserSistemaService controloUserSistemaService, IUsuarService usuarService)
        {
            _controloUserSistemaService = controloUserSistemaService;
            _usuarService = usuarService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista(bool activo)
        {
            var rsp = new Response<List<ControloUserSistemaDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloUserSistemaService.Lista(activo);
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
        public async Task<IActionResult> GetMaxCodigo(string userchave)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloUserSistemaService.GetMaxCodigo(userchave);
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
        [Route("GetControloUserSistema")]
        public async Task<IActionResult> GetControloUserSistema(string userchave)
        {
            var rsp = new Response<ControloUserSistemaDto>();
            try
            {
                rsp.Value = await _controloUserSistemaService.GetControloUserSistemas(userchave);
                rsp.Status = true;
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
        public async Task<IActionResult> Gravar([FromBody] ControloUserSistemaDto controloUser)
        {
            var rsp = new Response<ControloUserSistemaDto>();
            try
            {
                rsp.Status = true;
                var user = await _controloUserSistemaService.GetControloUserSist(controloUser.Userchave);

                var inicioTime = TimeSpan.Parse(controloUser.HoraInicio);
                var inicioDefault = DateTime.Now.Date + inicioTime;
                controloUser.DataInicioDefault = inicioDefault;
                var fimTime = TimeSpan.Parse(controloUser.HoraFim);
                var fimDefault = DateTime.Now.Date + fimTime;
                controloUser.DataFimDefault = fimDefault.AddDays(1);

                if (user == null)
                {
                    controloUser.Codigo = await _controloUserSistemaService.GetMaxCodigo(controloUser.Userchave);
                    rsp.Value = await _controloUserSistemaService.Criar(controloUser);
                }
                else
                {
                    rsp.Value = await _controloUserSistemaService.Update(controloUser, "permitir");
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
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] ControloUserSistemaDto controloUserSist)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _controloUserSistemaService.Editar(controloUserSist);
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
                rsp.Value = await _controloUserSistemaService.Eliminar(id);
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
