using Microsoft.AspNetCore.Mvc;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using SGRMA.Api.Utilitario;
using Microsoft.AspNetCore.Authorization;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeclaracaoController : ControllerBase
    {
        private readonly IDeclaracaoService _declaracaoService;

        public DeclaracaoController(IDeclaracaoService declaracaoService)
        {
            _declaracaoService = declaracaoService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<DeclaracaoDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _declaracaoService.Lista();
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
