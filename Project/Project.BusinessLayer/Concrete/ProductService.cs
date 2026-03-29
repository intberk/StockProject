using Project.BusinessLayer.Abstract;
using Project.BusinessLayer.DTO.Product;
using Project.EntityLayer.Entity;
using Project.EntityLayer.Repositories.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.Concrete
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(ToDto);
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product is null ? null : ToDto(product);
        }

        public async Task<ProductDto?> GetWithStockMovementsAsync(int id)
        {
            var product = await _productRepository.GetWithStockMovementsAsync(id);
            return product is null ? null : ToDto(product);
        }

        public async Task CreateAsync(CreateProductDto dto)
        {
            if (dto.ExpiryDate <= dto.ManufactureDate)
                throw new InvalidOperationException("Son kullanma tarihi üretim tarihinden önce olamaz.");

            var product = new Product
            {
                Name = dto.Name,
                Brand = dto.Brand,
                Model = dto.Model,
                ManufactureDate = dto.ManufactureDate,
                ExpiryDate = dto.ExpiryDate,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(UpdateProductDto dto)
        {
            if (dto.ExpiryDate <= dto.ManufactureDate)
                throw new InvalidOperationException("Son kullanma tarihi üretim tarihinden önce olamaz.");

            var product = await _productRepository.GetByIdAsync(dto.Id);
            if (product is null)
                throw new KeyNotFoundException($"Id={dto.Id} olan ürün bulunamadı.");

            product.Name = dto.Name;
            product.Brand = dto.Brand;
            product.Model = dto.Model;
            product.ManufactureDate = dto.ManufactureDate;
            product.ExpiryDate = dto.ExpiryDate;
            product.UpdatedAt = DateTime.UtcNow;

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
                throw new KeyNotFoundException($"Id={id} olan ürün bulunamadı.");

            if (product.CurrentStock > 0)
                throw new InvalidOperationException("Stokta ürün bulunduğu sürece ürün silinemez.");

            _productRepository.Delete(product);
            await _productRepository.SaveChangesAsync();
        }

        // Entity → DTO mapping
        private static ProductDto ToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Brand = p.Brand,
            Model = p.Model,
            ManufactureDate = p.ManufactureDate,
            ExpiryDate = p.ExpiryDate,
            CurrentStock = p.CurrentStock,
            CreatedAt = p.CreatedAt
        };
    }
}
