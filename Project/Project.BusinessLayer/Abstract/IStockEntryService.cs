using Project.BusinessLayer.DTO.StockEntry;
using Project.EntityLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.Abstract
{
   
        public interface IStockEntryService
        {
            Task<IEnumerable<StockEntryDto>> GetAllAsync();
            Task<IEnumerable<StockEntryDto>> GetByProductIdAsync(int productId);
            Task CreateAsync(CreateStockEntryDto dto);
        }
   
}
