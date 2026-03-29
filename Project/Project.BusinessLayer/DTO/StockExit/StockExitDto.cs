using Project.EntityLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.DTO.StockExit
{
    public class StockExitDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductBrand { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public ExitType ExitType { get; set; }
        public string ExitTypeDisplay => ExitType.ToString();
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
