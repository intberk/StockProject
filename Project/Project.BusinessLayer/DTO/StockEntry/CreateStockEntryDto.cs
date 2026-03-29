using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.DTO.StockEntry
{
    public class CreateStockEntryDto
    {
        [Required(ErrorMessage = "Ürün seçimi zorunludur.")]
        [Display(Name = "Ürün")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Miktar zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        [Display(Name = "Giriş Miktarı")]
        public int Quantity { get; set; }

        [MaxLength(300, ErrorMessage = "Notlar en fazla 300 karakter olabilir.")]
        [Display(Name = "Notlar")]
        public string? Notes { get; set; }
    }
}
