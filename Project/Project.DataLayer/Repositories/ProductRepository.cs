using Microsoft.EntityFrameworkCore;
using Project.DataLayer.Context;
using Project.EntityLayer.Entity;
using Project.EntityLayer.Repositories.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataLayer.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<Product?> GetWithStockMovementsAsync(int id)
            => await _context.Products
                .Include(p => p.StockEntries)
                .Include(p => p.StockExits)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var product = await _dbSet.FindAsync(productId);
            if (product is null) return;

            product.CurrentStock += quantity; // pozitif = giriş, negatif = çıkış
            product.UpdatedAt = DateTime.UtcNow;
            _dbSet.Update(product);
        }
    }
}
