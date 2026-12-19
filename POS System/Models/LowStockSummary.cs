

namespace POS_System.Models
{
    public class LowStockSummary
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public int QuantityOnHand { get; set; }
    }
}
