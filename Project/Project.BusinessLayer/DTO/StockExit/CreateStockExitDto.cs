using Project.EntityLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.DTO.StockExit
{
    public class CreateStockExitDto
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
        [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;
    }
}
