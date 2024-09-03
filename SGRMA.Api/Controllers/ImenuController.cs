using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using SGRMA.DTO.MenuCore;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImenuController : ControllerBase
    {
        private readonly IImenuService _imenuService;
        private readonly IImenuItemService _iimenuItemService;

        public ImenuController(IImenuService imenuService, IImenuItemService iimenuItemService)
        {
            _imenuService = imenuService;
            _iimenuItemService = iimenuItemService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista(string userchave)
        {
            var rsp = new Response<List<ImenuDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _imenuService.Lista(userchave);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp.Value);
        }
        
        [HttpGet]
        [Route("GetNavData")]
        public async Task<IActionResult> GetNavData(string userchave, bool develop)
        {
            var rsp = new Response<List<NavDataDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _imenuService.ListaCoreMenu(userchave,develop);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp.Value);
            
        }

        [Authorize]
        [HttpGet]
        [Route("GetLista")]
        public async Task<IActionResult> GetLista()
        {
            var rsp = new Response<List<ImenuDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _imenuService.GetLista();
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
        [Route("GetMenu")]
        public async Task<IActionResult> GetMenus(string descricao)
        {
            var rsp = new Response<List<ImenuDto>>();
            try
            {
                rsp.Value = await _imenuService.GetMenu(descricao);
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
        public async Task<IActionResult> Gravar([FromBody] ImenuDto menu)
        {
            var rsp = new Response<ImenuDto>();
            try
            {
                rsp.Value = await _imenuService.Criar(menu);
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
        [Route("GravarSubmenu")]
        public async Task<IActionResult> GravarSubmenus([FromBody] ImenuItemDto submenu)
        {
            var rsp = new Response<ImenuItemDto>();
            try
            {
                rsp.Value = await _iimenuItemService.CriarSubmenu(submenu);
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
        [HttpPut]
        [Route("Editar")]
        public async Task<IActionResult> Editar([FromBody] ImenuDto menu)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _imenuService.Editar(menu);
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
        [Route("EditarSubmenu")]
        public async Task<IActionResult> EditarSubmenus([FromBody] ImenuItemDto submenu)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _iimenuItemService.EditarSubmenu(submenu);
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
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _imenuService.Eliminar(id);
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
        [Route("EliminarSubmenu/{id:int}")]
        public async Task<IActionResult> EliminarSubmenus(int id)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _iimenuItemService.EliminarSubmenu(id);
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
