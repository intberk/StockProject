using Project.BusinessLayer.Abstract;
using Project.BusinessLayer.DTO.StockExit;
using Project.EntityLayer.Entity;
using Project.EntityLayer.Repositories.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.Concrete
{
    public class StockExitService : IStockExitService
    {
        private readonly IStockExitRepository _exitRepository;
        private readonly IProductRepository _productRepository;

        public StockExitService(
            IStockExitRepository exitRepository,
            IProductRepository productRepository)
        {
            _exitRepository = exitRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<StockExitDto>> GetAllAsync()
        {
            var exits = await _exitRepository.GetAllAsync();
            return exits.Select(ToDto);
        }

        public async Task<IEnumerable<StockExitDto>> GetByProductIdAsync(int productId)
        {
            var exits = await _exitRepository.GetByProductIdAsync(productId);
            return exits.Select(ToDto);
        }

        public async Task CreateAsync(CreateStockExitDto dto)
        {
            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product is null)
                throw new KeyNotFoundException("Ürün bulunamadı.");

            if (dto.Quantity <= 0)
                throw new InvalidOperationException("Çıkış miktarı 0'dan büyük olmalıdır.");

            if (dto.Quantity > product.CurrentStock)
                throw new InvalidOperationException(
                    $"Yetersiz stok! Mevcut: {product.CurrentStock}, Talep: {dto.Quantity}.");

            var exit = new StockExit
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                ExitType = dto.ExitType,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _exitRepository.AddAsync(exit);
            await _productRepository.UpdateStockAsync(dto.ProductId, -dto.Quantity);
            await _exitRepository.SaveChangesAsync();
        }

        private static StockExitDto ToDto(StockExit e) => new()
        {
            Id = e.Id,
            ProductId = e.ProductId,
            ProductName = e.Product?.Name ?? string.Empty,
            ProductBrand = e.Product?.Brand ?? string.Empty,
            Quantity = e.Quantity,
            ExitType = e.ExitType,
            Description = e.Description,
            CreatedAt = e.CreatedAt
        };
    }
}

