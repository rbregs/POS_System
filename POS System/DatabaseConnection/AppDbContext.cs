using Microsoft.EntityFrameworkCore;
using POS_System.Models;

namespace POS_System.DatabaseConnection
{
    public class AppDbContext : DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
<<<<<<< HEAD
        public DbSet<SaleDetail> SalesDetail { get; set; }
        public DbSet<Payment> Payments { get; set; }
=======
>>>>>>> feature/PaymentMethodRepository
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=InventorySystem;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
