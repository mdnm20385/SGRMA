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
    public class PcsController : ControllerBase
    {
        private readonly IPcsService _picService;
        private readonly IRecenService _recenService;

        public PcsController(IPcsService picService, IRecenService recenService)
        {
            _picService = picService;
            _recenService = recenService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<PicDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _picService.Lista();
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
        [Route("GetPic")]
        public async Task<IActionResult> GetPics(string nimNome, string login, string rol)
        {
            var rsp = new Response<List<PcsManceboDto>>();
            try
            {
                rsp.Value = await _picService.GetPics(nimNome, login, rol);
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
        [HttpGet]
        [Route("GetPicByNim")]
        public async Task<IActionResult> GetPicByNim(string nim, string login, string rol)
        {
            var rsp = new Response<List<PcsManceboDto>>();
            try
            {
                rsp.Value = await _picService.GetPics(nim, login, rol);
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
        [HttpGet]
        [Route("GetNomeContralador")]
        public async Task<IActionResult> GetNomeContraladors(string prov)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.GetNomeContralador(prov, "Chefe da Seccao de Testes Psicotecnica");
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
        [Route("GetControladorByNome")]
        public async Task<IActionResult> GetControladorByNomes(string nome)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.GetControladorByNome(nome);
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
        [Route("GetMedico")]
        public async Task<IActionResult> GetMedicos(string prov)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.GetNomeContralador(prov, "Chefe da Seccao Medica");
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
        [Route("OficialOrientador")]
        public async Task<IActionResult> OficialOrientadors(string prov)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.GetNomeContralador(prov, "Chefe da Seccao de Orientacao");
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
        [Route("PresidenteJunta")]
        public async Task<IActionResult> PresidenteJuntas(string prov)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.GetNomeContralador(prov, "Presidente da Junta");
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
        [Route("PresidenteJuntaByprov")]
        public async Task<IActionResult> PresidenteJuntaByprovs(string provchave)
        {
            var rsp = new Response<List<RecenDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _recenService.PresidenteJuntaByprov(provchave);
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
        public async Task<IActionResult> Gravar([FromBody] PicDto pic)
        {
            var rsp = new Response<PicDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _picService.Criar(pic);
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
        public async Task<IActionResult> Editar([FromBody] PicDto pic)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _picService.Editar(pic);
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
                rsp.Value = await _picService.Eliminar(id);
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
