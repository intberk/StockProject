using Project.BusinessLayer.DTO.StockExit;
using Project.EntityLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.Abstract
{
    public interface IStockExitService
    {
       
            Task<IEnumerable<StockExitDto>> GetAllAsync();
            Task<IEnumerable<StockExitDto>> GetByProductIdAsync(int productId);
            Task CreateAsync(CreateStockExitDto dto);
        }
    
}
