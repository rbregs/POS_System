using POS_System.Models;
using POS_System.DatabaseConnection;
using Microsoft.EntityFrameworkCore;

namespace POS_System.Repositories
{
    
    public class SalesRepository
    {
        public async Task<List<Sale>> GetAllAsync()
        { 
            await using var context = new AppDbContext();

            return await context.Sales
                .AsNoTracking()
                .Include(s => s.UserId)
                .Include(s => s.CustomerId)
                .OrderBy(s => s.SaleId)
                .ToListAsync();
        }

        public async Task<Sale?> GetByIdAsync(int saleId)
        {
            await using var context = new AppDbContext();

            return await context.Sales
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.SaleId == saleId);

        }
        
        public async Task AddAsync(Sale sale)
        {
            await using var context = new AppDbContext();

            context.Sales.Add(sale);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Sale sale)
        { 
            await using var context = new AppDbContext();

            context.Sales.Update(sale);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int saleId)
        {
            await using var context = new AppDbContext();

            Sale? sale = await context.Sales.FindAsync(saleId);

            if (sale != null)
            { 
                context.Sales.Remove(sale);
                await context.SaveChangesAsync();
            }
        }
    }
}
