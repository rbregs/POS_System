using Microsoft.EntityFrameworkCore;
using POS_System.DatabaseConnection;
using POS_System.Models;


namespace POS_System.Repositories
{
    public class ProductRepository
    {
        public async Task<List<Product>> GetAllAsync()
        {
            await using var context = new AppDbContext();

            return await context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.ProductId)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int productId)
        {
            await using var context = new AppDbContext();

            return await context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public async Task AddAsync(Product product)
        {
            await using var context = new AppDbContext();

            context.Products.Add(product);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        { 
            await using var context = new AppDbContext();

            context.Products.Update(product);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int productId)
        { 
            await using var context = new AppDbContext();

            Product? product = await context.Products.FindAsync(productId);
            if (product != null)
            { 
                context.Products.Remove(product);
                await context.SaveChangesAsync();
            }
        }


    }
}
