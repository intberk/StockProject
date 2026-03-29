using Microsoft.AspNetCore.Mvc.Rendering;
using Project.EntityLayer.Enums;
using System.ComponentModel.DataAnnotations;

namespace Project.UI.ViewModels.StockExit
{
    public class CreateStockExitViewModel
    {
        [Required(ErrorMessage = "Ürün seçimi zorunludur.")]
        [Display(Name = "Ürün")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Miktar zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        [Display(Name = "Çıkış Miktarı")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Çıkış tipi zorunludur.")]
        [Display(Name = "Çıkış Tipi")]
        public ExitType ExitType { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [MaxLength(500)]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        // Dropdown'lar
        public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> ExitTypes { get; set; } = new List<SelectListItem>();
    }
}
