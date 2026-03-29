using Project.BusinessLayer.DTO.StockExit;

namespace Project.UI.ViewModels.StockExit
{
    public class StockExitListViewModel
    {
        public IEnumerable<StockExitDto> Exits { get; set; } = new List<StockExitDto>();
        public int TotalExits { get; set; }
        public int TotalQuantity { get; set; }
    }
}
