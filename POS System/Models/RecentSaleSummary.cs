
namespace POS_System.Models
{
    public class RecentSaleSummary
    {
        
        public int SaleId { get; set; }
        public string PaymentMethod { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public DateTime DateTime { get; set; }

    }
}
