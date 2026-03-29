using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.EntityLayer.Entity
{
    public class StockEntry : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Giriş miktarı en az 1 olmalıdır.")]
        public int Quantity { get; set; }

        [MaxLength(300)]
        public string? Notes { get; set; }

        // Navigation property
        public Product Product { get; set; } = null!;
    }
}
