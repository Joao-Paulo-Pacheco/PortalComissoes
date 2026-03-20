using Microsoft.AspNetCore.Mvc;
using Portal.Application.AppServices.Vendedores;
using Portal.Application.DTOs;
using Portal.Web.ViewModels.Vendedores;

namespace Portal.Web.Controllers
{
    public class VendedorMvcController : Controller
    {
        private readonly IAplicVendedor _aplicVendedor;

        public VendedorMvcController(IAplicVendedor aplicVendedor)
        {
            _aplicVendedor = aplicVendedor;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var vendedores = _aplicVendedor.RecuperarTodos();

            var vm = vendedores.Select(v => new ListarVendedorViewModel
            {
                Id = v.Id,
                NomeCompleto = v.NomeCompleto,
                Cpf = v.Cpf.Value,
                Email = v.Email.Value,
                Telefone = v.Telefone,
                PercentualComissao = v.PercentualComissao,
                Ativo = v.Ativo,
                DataCadastro = v.DataCadastro
            }).ToList();

            return View(vm);
        }

        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SalvarVendedorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SalvarVendedorViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                var dto = new SalvarVendedorDTO
                {
                    NomeCompleto = vm.NomeCompleto,
                    Cpf = vm.Cpf,
                    Email = vm.Email,
                    Telefone = vm.Telefone,
                    PercentualComissao = vm.PercentualComissao
                };

                _aplicVendedor.Inserir(dto);

                TempData["Sucesso"] = "Vendedor cadastrado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }
        #endregion

        #region Edit

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var vendedor = _aplicVendedor.RecuperarPorId(id);

            if (vendedor == null)
                return NotFound();

            var vm = new SalvarVendedorViewModel
            {
                Id = vendedor.Id,
                NomeCompleto = vendedor.NomeCompleto,
                Cpf = vendedor.Cpf.Value,
                Email = vendedor.Email.Value,
                Telefone = vendedor.Telefone,
                PercentualComissao = vendedor.PercentualComissao
            };

            return View(vm);
        }
        #endregion

        #region Edit

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SalvarVendedorViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                var dto = new SalvarVendedorDTO
                {
                    Id = vm.Id ?? Guid.Empty,
                    NomeCompleto = vm.NomeCompleto,
                    Cpf = vm.Cpf,
                    Email = vm.Email,
                    Telefone = vm.Telefone,
                    PercentualComissao = vm.PercentualComissao
                };

                _aplicVendedor.Editar(dto.Id.Value, dto);

                TempData["Sucesso"] = "Vendedor alterado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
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
                _aplicVendedor.Remover(id);
                TempData["Sucesso"] = "Vendedor excluído com sucesso.";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Ativar

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ativar(Guid id)
        {
            try
            {
                _aplicVendedor.Ativar(id);
                TempData["Sucesso"] = "Vendedor ativado com sucesso.";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Inativar

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Inativar(Guid id)
        {
            try
            {
                _aplicVendedor.Inativar(id);
                TempData["Sucesso"] = "Vendedor inativado com sucesso.";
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