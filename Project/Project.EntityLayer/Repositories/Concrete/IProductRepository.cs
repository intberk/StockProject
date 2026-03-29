using Project.EntityLayer.Entity;
using Project.EntityLayer.Repositories.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.EntityLayer.Repositories.Concrete
{
    public interface IProductRepository : IRepository<Product>
    {
        // Stok hareketleriyle birlikte ürünü getir
        Task<Product?> GetWithStockMovementsAsync(int id);

        // Stok miktarını güncelle
        Task UpdateStockAsync(int productId, int quantity);
    }
}
