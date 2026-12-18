
namespace POS_System.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int SaleId { get; set; }
        public int PaymentMethodId { get; set; }
        public decimal AmountPaid { get; set; }
    }
}
