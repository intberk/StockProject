using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.DTO.Product
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [MaxLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir.")]
        [Display(Name = "Ürün Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Marka zorunludur.")]
        [MaxLength(100, ErrorMessage = "Marka en fazla 100 karakter olabilir.")]
        [Display(Name = "Marka")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model zorunludur.")]
        [MaxLength(100, ErrorMessage = "Model en fazla 100 karakter olabilir.")]
        [Display(Name = "Model")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Üretim tarihi zorunludur.")]
        [Display(Name = "Üretim Tarihi")]
        public DateTime ManufactureDate { get; set; }

        [Required(ErrorMessage = "Son kullanma tarihi zorunludur.")]
        [Display(Name = "Son Kullanma Tarihi")]
        public DateTime ExpiryDate { get; set; }
    }
}
