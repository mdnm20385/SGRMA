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
    public class AuxiliarController : ControllerBase
    {
        private readonly IAuxiliarService _auxiliarService;

        public AuxiliarController(IAuxiliarService auxiliarService)
        {
            _auxiliarService = auxiliarService;
        }

        [Authorize]
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<AuxiliarDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _auxiliarService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(int tabela)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _auxiliarService.GetMaxCodigo(tabela);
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
        [Route("GetAuxiliar")]
        public async Task<IActionResult> GetAuxiliars(string descricao,string tabela)
        {
            var rsp = new Response<List<AuxiliarDto>>();
            try
            {
                rsp.Value = await _auxiliarService.Lista(descricao, tabela);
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
        [Route("GetAuxiliarByTable")]
        public async Task<IActionResult> GetAuxiliarByTables(int tabela)
        {
            var rsp = new Response<List<AuxiliarDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _auxiliarService.GetAuxiliarByTables(tabela);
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
        [Route("GetOpcaoAno")]
        public async Task<IActionResult> GetOpcaoAnos(string opcao)
        {
            var rsp = string.Empty;
            try
            {
                var aux = await _auxiliarService.GetAuxiliarByDesc(opcao);
                if (aux != null)
                {
                    rsp = aux.Auxiliarchave;
                }
            }
            catch
            {
                // ignored
            }

            return Ok(rsp);
        }

        [Authorize]
        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] AuxiliarDto auxiliar)
        {
            var rsp = new Response<AuxiliarDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _auxiliarService.Criar(auxiliar);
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
        public async Task<IActionResult> Editar([FromBody] AuxiliarDto auxiliar)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _auxiliarService.Editar(auxiliar);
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
                rsp.Value = await _auxiliarService.Eliminar(id);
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
