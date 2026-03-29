using System.ComponentModel.DataAnnotations;

namespace Project.UI.ViewModels.Product
{
    public class UpdateProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [MaxLength(150)]
        [Display(Name = "Ürün Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Marka zorunludur.")]
        [MaxLength(100)]
        [Display(Name = "Marka")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model zorunludur.")]
        [MaxLength(100)]
        [Display(Name = "Model")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Üretim tarihi zorunludur.")]
        [Display(Name = "Üretim Tarihi")]
        [DataType(DataType.Date)]
        public DateTime ManufactureDate { get; set; }

        [Required(ErrorMessage = "Son kullanma tarihi zorunludur.")]
        [Display(Name = "Son Kullanma Tarihi")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }
    }
}
