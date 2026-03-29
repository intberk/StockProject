using Project.EntityLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.EntityLayer.Entity
{
    public class StockExit : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Çıkış miktarı en az 1 olmalıdır.")]
        public int Quantity { get; set; }

        [Required]
        public ExitType ExitType { get; set; }

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        // Navigation property
        public Product Product { get; set; } = null!;
    }
}
