
namespace POS_System.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal ProductPrice { get; set; }
        public string QuantityOnHand { get; set; } = "";

        public Category ? Category {get; set;}
    }
}
