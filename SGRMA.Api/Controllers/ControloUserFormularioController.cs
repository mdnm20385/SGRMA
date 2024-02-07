using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SGRMA.Api.Utilitario;
using SGRMA.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using SGRMA.BLL.Servico.Interface;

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

        

        [HttpGet]
        [Route("GetControloUserForm")]
        public async Task<IActionResult> GetControloUserFormulario(string username,string login, DateTime dataInicio, DateTime dataFim, int currentNumber, int pagesize)
        {

            BLL.Servico.PaginationResponse<List<ControloUserFormularioDto>> rsp = null;
            try
            {
                if (!string.IsNullOrEmpty(username) && username.Trim() != "undefined".Trim() && !string.IsNullOrEmpty(login) && login.Trim() != "undefined".Trim() )
                    //&&
                    //!string.IsNullOrEmpty(dataInicio) && dataInicio.Trim() != "Invalid date".Trim() && !string.IsNullOrEmpty(dataFim) && dataFim.Trim() != "Invalid date".Trim())
                {
                    rsp = await _controloUserService.GetControloUserFormulario(username,login, dataInicio, dataFim, currentNumber, pagesize);
                    rsp.Status = true;
                }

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
