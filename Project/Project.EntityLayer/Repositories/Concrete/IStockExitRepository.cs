using Project.EntityLayer.Entity;
using Project.EntityLayer.Repositories.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.EntityLayer.Repositories.Concrete
{
    public interface IStockExitRepository : IRepository<StockExit>
    {
        // Ürüne ait tüm çıkışları getir
        Task<IEnumerable<StockExit>> GetByProductIdAsync(int productId);
    }
}
