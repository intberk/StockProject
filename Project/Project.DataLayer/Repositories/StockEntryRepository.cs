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
    public class StockEntryRepository : Repository<StockEntry>, IStockEntryRepository
    {
        public StockEntryRepository(AppDbContext context) : base(context) { }

        public override async Task<IEnumerable<StockEntry>> GetAllAsync()
           => await _context.StockEntries
               .Include(e => e.Product)
               .OrderByDescending(e => e.CreatedAt)
               .ToListAsync();

        public async Task<IEnumerable<StockEntry>> GetByProductIdAsync(int productId)
            => await _context.StockEntries
                .Include(e => e.Product)
                .Where(e => e.ProductId == productId)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
    }
}
