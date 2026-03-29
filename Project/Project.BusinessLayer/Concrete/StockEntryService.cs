using Project.BusinessLayer.Abstract;
using Project.BusinessLayer.DTO.StockEntry;
using Project.EntityLayer.Entity;
using Project.EntityLayer.Repositories.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.Concrete
{
    public class StockEntryService : IStockEntryService
    {
        private readonly IStockEntryRepository _entryRepository;
        private readonly IProductRepository _productRepository;

        public StockEntryService(
            IStockEntryRepository entryRepository,
            IProductRepository productRepository)
        {
            _entryRepository = entryRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<StockEntryDto>> GetAllAsync()
        {
            var entries = await _entryRepository.GetAllAsync();
            return entries.Select(ToDto);
        }

        public async Task<IEnumerable<StockEntryDto>> GetByProductIdAsync(int productId)
        {
            var entries = await _entryRepository.GetByProductIdAsync(productId);
            return entries.Select(ToDto);
        }

        public async Task CreateAsync(CreateStockEntryDto dto)
        {
            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product is null)
                throw new KeyNotFoundException("Ürün bulunamadı.");

            if (dto.Quantity <= 0)
                throw new InvalidOperationException("Giriş miktarı 0'dan büyük olmalıdır.");

            var entry = new StockEntry
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _entryRepository.AddAsync(entry);
            await _productRepository.UpdateStockAsync(dto.ProductId, +dto.Quantity);
            await _entryRepository.SaveChangesAsync();
        }

        private static StockEntryDto ToDto(StockEntry e) => new()
        {
            Id = e.Id,
            ProductId = e.ProductId,
            ProductName = e.Product?.Name ?? string.Empty,
            ProductBrand = e.Product?.Brand ?? string.Empty,
            Quantity = e.Quantity,
            Notes = e.Notes,
            CreatedAt = e.CreatedAt
        };
    }
}
