using Project.EntityLayer.Entity;
using Project.EntityLayer.Repositories.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.EntityLayer.Repositories.Concrete
{
    public interface IStockEntryRepository : IRepository<StockEntry>
    {
        // Ürüne ait tüm girişleri getir
        Task<IEnumerable<StockEntry>> GetByProductIdAsync(int productId);
    }
}
