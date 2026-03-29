using Project.BusinessLayer.DTO.StockEntry;

namespace Project.UI.ViewModels.StockEntry
{
    public class StockEntryListViewModel
    {
        public IEnumerable<StockEntryDto> Entries { get; set; } = new List<StockEntryDto>();
        public int TotalEntries { get; set; }
        public int TotalQuantity { get; set; }
    }
}
