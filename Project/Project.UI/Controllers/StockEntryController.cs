using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project.BusinessLayer.Abstract;
using Project.BusinessLayer.DTO.StockEntry;
using Project.UI.ViewModels.StockEntry;

namespace Project.UI.Controllers
{
    public class StockEntryController : Controller
    {
        private readonly IStockEntryService _stockEntryService;
        private readonly IProductService _productService;

        public StockEntryController(
            IStockEntryService stockEntryService,
            IProductService productService)
        {
            _stockEntryService = stockEntryService;
            _productService = productService;
        }

        // GET: /StockEntry
        public async Task<IActionResult> Index()
        {
            var entries = await _stockEntryService.GetAllAsync();
            var vm = new StockEntryListViewModel
            {
                Entries = entries,
                TotalEntries = entries.Count(),
                TotalQuantity = entries.Sum(e => e.Quantity)
            };
            return View(vm);
        }

        // GET: /StockEntry/Create
        public async Task<IActionResult> Create()
        {
            var vm = await BuildCreateViewModelAsync();
            return View(vm);
        }

        // POST: /StockEntry/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStockEntryViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Products = await GetProductSelectListAsync();
                return View(vm);
            }

            try
            {
                var dto = new CreateStockEntryDto
                {
                    ProductId = vm.ProductId,
                    Quantity = vm.Quantity,
                    Notes = vm.Notes
                };

                await _stockEntryService.CreateAsync(dto);
                TempData["Success"] = "Stok girişi başarıyla kaydedildi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                vm.Products = await GetProductSelectListAsync();
                return View(vm);
            }
        }

        // Yardımcı metodlar
        private async Task<CreateStockEntryViewModel> BuildCreateViewModelAsync() => new()
        {
            Products = await GetProductSelectListAsync()
        };

        private async Task<IEnumerable<SelectListItem>> GetProductSelectListAsync()
        {
            var products = await _productService.GetAllAsync();
            return products.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Brand} - {p.Name} (Stok: {p.CurrentStock})"
            });
        }
    }
}
