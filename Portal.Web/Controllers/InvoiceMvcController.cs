using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Application.AppServices.Invoices;
using Portal.Application.AppServices.Vendedores;
using Portal.Application.DTOs;
using Portal.Web.ViewModels;
using static Portal.Domain.Enumeradores;

namespace Portal.Web.Controllers
{
    public class InvoiceMvcController : Controller
    {
        #region ctor

        private readonly IAplicInvoice _aplicInvoice;
        private readonly IAplicVendedor _aplicVendedor;

        public InvoiceMvcController(IAplicInvoice aplicInvoice, IAplicVendedor aplicVendedor)
        {
            _aplicInvoice = aplicInvoice;
            _aplicVendedor = aplicVendedor;
        }
        #endregion

        #region Index

        [HttpGet]
        public IActionResult Index()
        {
            var invoices = _aplicInvoice.RecuperarTodosComIncludes();

            var vm = invoices.Select(i => new ListarInvoiceViewModel
            {
                Id = i.Id,
                Numero = i.Numero,
                DataEmissao = i.DataEmissao,
                VendedorId = i.VendedorId,
                NomeVendedor = i.Vendedor != null ? i.Vendedor.NomeCompleto : "",
                Cliente = i.Cliente,
                DocumentoCliente = i.DocumentoCliente,
                ValorTotal = i.ValorTotal,
                Status = i.Status,
                ValorComissao = i.Comissao != null ? i.Comissao.ValorComissao : 0
            }).ToList();

            return View(vm);
        }
        #endregion

        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new SalvarInvoiceViewModel
            {
                Status = 0
            };

            CarregarCombos(vm);
            return View(vm);
        }
        #endregion

        #region Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SalvarInvoiceViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                CarregarCombos(vm);
                return View(vm);
            }

            try
            {
                var dto = new InserirInvoiceDTO
                {
                    VendedorId = vm.VendedorId,
                    Cliente = vm.Cliente,
                    DocumentoCliente = vm.DocumentoCliente,
                    ValorTotal = vm.ValorTotal,
                    Observacoes = vm.Observacoes
                };

                _aplicInvoice.Inserir(dto);

                TempData["Sucesso"] = "Invoice cadastrada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                CarregarCombos(vm);
                return View(vm);
            }
        }
        #endregion

        #region Editar

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var invoice = _aplicInvoice.RecuperarPorId(id);

            if (invoice == null)
                return NotFound();

            var vm = new SalvarInvoiceViewModel
            {
                Id = invoice.Id,
                VendedorId = invoice.VendedorId,
                Cliente = invoice.Cliente,
                DocumentoCliente = invoice.DocumentoCliente,
                ValorTotal = invoice.ValorTotal,
                Status = invoice.Status,
                Observacoes = invoice.Observacoes
            };

            CarregarCombos(vm);
            return View(vm);
        }
        #endregion

        #region Edit

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SalvarInvoiceViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                CarregarCombos(vm);
                return View(vm);
            }

            try
            {
                var dto = new EditarInvoiceDTO
                {
                    Id = vm.Id ?? Guid.Empty,
                    VendedorId = vm.VendedorId,
                    Cliente = vm.Cliente,
                    DocumentoCliente = vm.DocumentoCliente,
                    ValorTotal = vm.ValorTotal,
                    Status = vm.Status,
                    Observacoes = vm.Observacoes
                };

                _aplicInvoice.Editar(dto.Id.Value, dto);

                TempData["Sucesso"] = "Invoice alterada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                CarregarCombos(vm);
                return View(vm);
            }
        }
        #endregion

        #region Delete

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            try
            {
                _aplicInvoice.Remover(id);
                TempData["Sucesso"] = "Invoice excluída com sucesso.";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region CarregarCombos

        private void CarregarCombos(SalvarInvoiceViewModel vm)
        {
            var vendedores = _aplicVendedor.RecuperarTodos()
                .Where(v => v.Ativo)
                .OrderBy(v => v.NomeCompleto)
                .ToList();

            vm.Vendedores = vendedores.Select(v => new SelectListItem
            {
                Value = v.Id.ToString(),
                Text = v.NomeCompleto
            }).ToList();

            vm.Statuses = new List<SelectListItem>
            {
                new SelectListItem("Pendente", "0"),
                new SelectListItem("Aprovada", "1"),
                new SelectListItem("Cancelada", "2")
            };
        }
        #endregion

        #region Aprovar

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Aprovar(Guid id)
        {
            try
            {
                _aplicInvoice.Aprovar(id);
                TempData["Sucesso"] = "Invoice aprovada com sucesso.";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Cancelar

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancelar(Guid id)
        {
            try
            {
                _aplicInvoice.Cancelar(id);
                TempData["Sucesso"] = "Invoice cancelada com sucesso.";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion


    }
}
