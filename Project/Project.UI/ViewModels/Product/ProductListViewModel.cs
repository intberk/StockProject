using Project.BusinessLayer.DTO.Product;

namespace Project.UI.ViewModels.Product
{
    public class ProductListViewModel
    {
        public IEnumerable<ProductDto> Products { get; set; } = new List<ProductDto>();
        public int TotalProducts { get; set; }
        public int TotalStock { get; set; }
    }
}
