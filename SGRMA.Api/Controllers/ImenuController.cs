using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
            

//            List<NavData> navItems = new List<NavData>
//{
//    new NavData
//    {
//        Name = "Dashboard",
//        Url = "/dashboard",
//        IconComponent = new IconComponent { Name = "cil-speedometer" },
//        Badge = new Badge { Color = "info" }
//    },
//    new NavData
//    {
//        Title = true,
//        Name = "Components"
//    },
//    new NavData
//    {
//        Name = "Base",
//        Url = "/base",
//        IconComponent = new IconComponent { Name = "cil-puzzle" },
//        Children = new List<NavData>
//        {
//            new NavData { Name = "Accordion", Url = "/base/accordion",IconComponent = new IconComponent { Name = "cil-puzzle" }},
//            new NavData { Name = "Breadcrumbs", Url = "/base/breadcrumbs" },
//            new NavData { Name = "Cards", Url = "/base/cards" },
//            new NavData { Name = "Carousel", Url = "/base/carousel" },
//            new NavData { Name = "Collapse", Url = "/base/collapse" },
//            new NavData { Name = "List Group", Url = "/base/list-group" },
//            new NavData { Name = "Navs & Tabs", Url = "/base/navs" },
//            new NavData { Name = "Pagination", Url = "/base/pagination" },
//            new NavData { Name = "Placeholder", Url = "/base/placeholder" },
//            new NavData { Name = "Popovers", Url = "/base/popovers" },
//            new NavData { Name = "Progress", Url = "/base/progress" },
//            new NavData { Name = "Spinners", Url = "/base/spinners" },
//            new NavData { Name = "Tables", Url = "/base/tables" },
//            new NavData { Name = "Tabs", Url = "/base/tabs" },
//            new NavData { Name = "Tooltips", Url = "/base/tooltips" }
//        }
//    },
//    new NavData
//    {
//        Name = "Buttons",
//        Url = "/buttons",
//        IconComponent = new IconComponent { Name = "cil-cursor" },
//        Children = new List<NavData>
//        {
//            new NavData { Name = "Buttons", Url = "/buttons/buttons" },
//            new NavData { Name = "Button groups", Url = "/buttons/button-groups" },
//            new NavData { Name = "Dropdowns", Url = "/buttons/dropdowns" }
//        }
//    },
//    new NavData
//    {
//        Name = "Forms",
//        Url = "/forms",
//        IconComponent = new IconComponent { Name = "cil-notes" },
//        Children = new List<NavData>
//        {
//            new NavData { Name = "Form Control", Url = "/forms/form-control" },
//            new NavData { Name = "Select", Url = "/forms/select" },
//            new NavData { Name = "Checks & Radios", Url = "/forms/checks-radios" },
//            new NavData { Name = "Range", Url = "/forms/range" },
//            new NavData { Name = "Input Group", Url = "/forms/input-group" },
//            new NavData { Name = "Floating Labels", Url = "/forms/floating-labels" },
//            new NavData { Name = "Layout", Url = "/forms/layout" },
//            new NavData { Name = "Validation", Url = "/forms/validation" }
//        }
//    },
//    new NavData
//    {
//        Name = "Charts",
//        Url = "/charts",
//        IconComponent = new IconComponent { Name = "cil-chart-pie" }
//    },
//    new NavData
//    {
//        Name = "Icons",
//        IconComponent = new IconComponent { Name = "cil-star" },
//        Url = "/icons",
//        Children = new List<NavData>
//        {
//            new NavData
//            {
//                Name = "CoreUI Free",
//                Url = "/icons/coreui-icons",
//                Badge = new Badge { Color = "success", Text = "FREE" }
//            },
//            new NavData { Name = "CoreUI Flags", Url = "/icons/flags" },
//            new NavData { Name = "CoreUI Brands", Url = "/icons/brands" }
//        }
//    },
//    new NavData
//    {
//        Name = "Notifications",
//        Url = "/notifications",
//        IconComponent = new IconComponent { Name = "cil-bell" },
//        Children = new List<NavData>
//        {
//            new NavData { Name = "Alerts", Url = "/notifications/alerts" },
//            new NavData { Name = "Badges", Url = "/notifications/Badges" },
//            new NavData { Name = "Modal", Url = "/notifications/modal" },
//            new NavData { Name = "Toast", Url = "/notifications/toasts" }
//        }
//    },
//};




//            return navItems;
        }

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

        [HttpGet]
        [Route("GetMenu")]
        public async Task<IActionResult> GetMenus(string descricao, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<ImenuDto>> rsp = null;
            try
            {
                rsp = await _imenuService.GetMenu(descricao, currentNumber, pagesize);
                rsp.Status = true;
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
        public async Task<IActionResult> Gravar([FromBody] ImenuDto menu)
        {
            var rsp = new Response<ImenuDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _imenuService.Criar(menu);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpPost]
        [Route("GravarSubmenu")]
        public async Task<IActionResult> GravarSubmenus([FromBody] ImenuItemDto submenu)
        {
            var rsp = new Response<ImenuItemDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _iimenuItemService.CriarSubmenu(submenu);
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
