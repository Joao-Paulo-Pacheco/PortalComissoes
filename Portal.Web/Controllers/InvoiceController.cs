using Microsoft.AspNetCore.Mvc;
using Portal.Application.AppServices.Invoices;
using Portal.Application.DTOs;

namespace Portal.Web.Controllers
{
    [ApiController]
    [Route("api/invoice")]
    public class InvoiceController : ControllerBase
    {
        #region ctor
        private readonly IAplicInvoice _aplicInvoice;

        public InvoiceController(IAplicInvoice aplicInvoice)
        {
            _aplicInvoice = aplicInvoice;
        }
        #endregion

        #region Listar

        [Route("Listar")]
        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                var Invoicees = _aplicInvoice.RecuperarTodos();
                return Ok(Invoicees);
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
        public IActionResult Inserir(InserirInvoiceDTO dto)
        {
            try
            {
                _aplicInvoice.Inserir(dto);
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
        public IActionResult Ativar([FromRoute] Guid id, [FromBody] EditarInvoiceDTO dto)
        {
            try
            {
                _aplicInvoice.Editar(id, dto);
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
                _aplicInvoice.Remover(id);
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
