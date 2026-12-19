

namespace POS_System.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public int UserId { get; set; }
        public int CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalSale { get; set; }


        public User User { get; set; } = null!;
        public Customer? Customer { get; set; }
    }
}
