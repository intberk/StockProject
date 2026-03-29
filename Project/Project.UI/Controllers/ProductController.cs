using Microsoft.AspNetCore.Mvc;
using Project.BusinessLayer.Abstract;
using Project.BusinessLayer.DTO.Product;
using Project.UI.ViewModels.Product;

namespace Project.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: /Product
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();  // ← parametresiz
            var vm = new ProductListViewModel
            {
                Products = products,
                TotalProducts = products.Count(),
                TotalStock = products.Sum(p => p.CurrentStock)
            };
            return View(vm);
        }

        // GET: /Product/Create
        public IActionResult Create() => View(new CreateProductViewModel());

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                var dto = new CreateProductDto
                {
                    Name = vm.Name,
                    Brand = vm.Brand,
                    Model = vm.Model,
                    ManufactureDate = vm.ManufactureDate,
                    ExpiryDate = vm.ExpiryDate
                };

                await _productService.CreateAsync(dto);
                TempData["Success"] = "Ürün başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        // GET: /Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _productService.GetByIdAsync(id);
            if (dto is null) return NotFound();

            var vm = new UpdateProductViewModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Brand = dto.Brand,
                Model = dto.Model,
                ManufactureDate = dto.ManufactureDate,
                ExpiryDate = dto.ExpiryDate
            };

            return View(vm);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProductViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                var dto = new UpdateProductDto
                {
                    Id = vm.Id,
                    Name = vm.Name,
                    Brand = vm.Brand,
                    Model = vm.Model,
                    ManufactureDate = vm.ManufactureDate,
                    ExpiryDate = vm.ExpiryDate
                };

                await _productService.UpdateAsync(dto);
                TempData["Success"] = "Ürün başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        // POST: /Product/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteAsync(id);
                TempData["Success"] = "Ürün başarıyla silindi.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
