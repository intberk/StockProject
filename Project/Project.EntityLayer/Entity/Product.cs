using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.EntityLayer.Entity
{
    public class Product : BaseEntity
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Model { get; set; } = string.Empty;

        public DateTime ManufactureDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        // Anlık stok miktarı — Service katmanı bu alanı günceller
        public int CurrentStock { get; set; } = 0;

        // Navigation properties
        public ICollection<StockEntry> StockEntries { get; set; } = new List<StockEntry>();
        public ICollection<StockExit> StockExits { get; set; } = new List<StockExit>();
    }
}
