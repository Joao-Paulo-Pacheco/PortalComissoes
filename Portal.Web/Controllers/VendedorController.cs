using Microsoft.AspNetCore.Mvc;
using Portal.Application.AppServices.Vendedores;
using Portal.Application.DTOs;

namespace Portal.Web.Controllers
{
    [ApiController]
    [Route("api/vendedor")]
    public class VendedorController : ControllerBase
    {
        #region ctor
        private readonly IAplicVendedor _aplicVendedor;

        public VendedorController(IAplicVendedor aplicVendedor)
        {
            _aplicVendedor = aplicVendedor;
        }
        #endregion

        #region Listar

        [Route("Listar")]
        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                var vendedores = _aplicVendedor.RecuperarTodos();
                return Ok(vendedores);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
        #endregion

        #region Inserir

        [Route("Inserir")]
        [HttpPost]
        public IActionResult Inserir(SalvarVendedorDTO dto)
        {
            try
            {
                _aplicVendedor.Inserir(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
        #endregion

        #region Ativar

        [Route("Ativar/{id}")]
        [HttpPut]
        public IActionResult Ativar([FromRoute] Guid id)
        {
            try
            {
                _aplicVendedor.Ativar(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
        #endregion

        #region Inativar

        [Route("Inativar/{id}")]
        [HttpPut]
        public IActionResult Inativar([FromRoute] Guid id)
        {
            try
            {
                _aplicVendedor.Inativar(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
        #endregion

        #region Editar

        [Route("Editar/{id}")]
        [HttpPut]
        public IActionResult Ativar([FromRoute] Guid id, [FromBody] SalvarVendedorDTO dto)
        {
            try
            {
                _aplicVendedor.Editar(id, dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
        #endregion

        #region Remover

        [Route("Remover/{id}")]
        [HttpDelete]
        public IActionResult Remover([FromRoute] Guid id)
        {
            try
            {
                _aplicVendedor.Remover(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
        #endregion
    }
}
