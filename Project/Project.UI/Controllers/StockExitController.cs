using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project.BusinessLayer.Abstract;
using Project.BusinessLayer.DTO.StockExit;
using Project.EntityLayer.Enums;
using Project.UI.ViewModels.StockExit;

namespace Project.UI.Controllers
{
    
        public class StockExitController : Controller
        {
            private readonly IStockExitService _stockExitService;
            private readonly IProductService _productService;

            public StockExitController(
                IStockExitService stockExitService,
                IProductService productService)
            {
                _stockExitService = stockExitService;
                _productService = productService;
            }

            // GET: /StockExit
            public async Task<IActionResult> Index()
            {
                var exits = await _stockExitService.GetAllAsync();
                var vm = new StockExitListViewModel
                {
                    Exits = exits,
                    TotalExits = exits.Count(),
                    TotalQuantity = exits.Sum(e => e.Quantity)
                };
                return View(vm);
            }

            // GET: /StockExit/Create
            public async Task<IActionResult> Create()
            {
                var vm = await BuildCreateViewModelAsync();
                return View(vm);
            }

            // POST: /StockExit/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(CreateStockExitViewModel vm)
            {
                if (!ModelState.IsValid)
                {
                    vm.Products = await GetProductSelectListAsync();
                    vm.ExitTypes = GetExitTypeSelectList();
                    return View(vm);
                }

                try
                {
                    var dto = new CreateStockExitDto
                    {
                        ProductId = vm.ProductId,
                        Quantity = vm.Quantity,
                        ExitType = vm.ExitType,
                        Description = vm.Description
                    };

                    await _stockExitService.CreateAsync(dto);
                    TempData["Success"] = "Stok çıkışı başarıyla kaydedildi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    vm.Products = await GetProductSelectListAsync();
                    vm.ExitTypes = GetExitTypeSelectList();
                    return View(vm);
                }
            }

            // Yardımcı metodlar
            private async Task<CreateStockExitViewModel> BuildCreateViewModelAsync() => new()
            {
                Products = await GetProductSelectListAsync(),
                ExitTypes = GetExitTypeSelectList()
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

            private static IEnumerable<SelectListItem> GetExitTypeSelectList()
                => Enum.GetValues<ExitType>().Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                });
        }
    }

