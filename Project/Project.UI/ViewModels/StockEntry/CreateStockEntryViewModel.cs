using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Project.UI.ViewModels.StockEntry
{
    public class CreateStockEntryViewModel
    {
        [Required(ErrorMessage = "Ürün seçimi zorunludur.")]
        [Display(Name = "Ürün")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Miktar zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        [Display(Name = "Giriş Miktarı")]
        public int Quantity { get; set; }

        [MaxLength(300)]
        [Display(Name = "Notlar")]
        public string? Notes { get; set; }

        // Dropdown için ürün listesi
        public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
    }
}
