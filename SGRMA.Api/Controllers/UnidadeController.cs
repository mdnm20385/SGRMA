using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SGRMA.Api.Utilitario;
using SGRMA.BLL.Servico.Interface;
using SGRMA.DTO;

namespace SGRMA.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnidadeController : ControllerBase
    {
        private readonly IUnidadeService _unidadeService;

        public UnidadeController(IUnidadeService unidadeService)
        {
            _unidadeService = unidadeService;
        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<UnidadeDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeService.Lista();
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
        public async Task<IActionResult> GetMaxCodigo(int tipo)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeService.GetMaxCodigo(tipo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }


        [HttpGet]
        [Route("GetUnidade")]
        public async Task<IActionResult> GetUnidades(string descricao,string tipo, int currentNumber, int pagesize)
        {
            BLL.Servico.PaginationResponse<List<UnidadeDto>> rsp = null;
            try
            {
                rsp = await _unidadeService.Lista(descricao, tipo, currentNumber, pagesize);
                rsp.Status = true;
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }
        

        [HttpGet]
        [Route("GetUnidadeTipo")]
        public async Task<IActionResult> GetUnidadeTipos(string tipo)
        {
            var rsp = new Response<List<UnidadeDto>>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeService.GetUnidadeTipos(tipo);
            }
            catch (Exception ex)
            {
                rsp.Status = false;
                rsp.Msg = ex.Message;
            }

            return Ok(rsp);
        }

        [HttpGet]
        [Route("GetUnidadechave")]
        public async Task<IActionResult> GetUnidadechaves(string unid)
        {

            var rsp = string.Empty;
            try
            {
                rsp = await _unidadeService.GetUnidadechave(unid);
            }
            catch
            {
                //rsp.Status = false;
                //rsp.Msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPost]
        [Route("Gravar")]
        public async Task<IActionResult> Gravar([FromBody] UnidadeDto unidade)
        {
            var rsp = new Response<UnidadeDto>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeService.Criar(unidade);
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
        public async Task<IActionResult> Editar([FromBody] UnidadeDto unidade)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeService.Editar(unidade);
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
        public async Task<IActionResult> Eliminar(string id)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.Status = true;
                rsp.Value = await _unidadeService.Eliminar(id);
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
