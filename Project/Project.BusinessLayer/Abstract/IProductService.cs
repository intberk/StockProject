using Project.BusinessLayer.DTO.Product;
using Project.EntityLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.Abstract
{
   
        public interface IProductService
        {
            Task<IEnumerable<ProductDto>> GetAllAsync();
            Task<ProductDto?> GetByIdAsync(int id);
            Task<ProductDto?> GetWithStockMovementsAsync(int id);
            Task CreateAsync(CreateProductDto dto);
            Task UpdateAsync(UpdateProductDto dto);
            Task DeleteAsync(int id);
        }
    
}
