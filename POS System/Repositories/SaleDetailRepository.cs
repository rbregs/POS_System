using POS_System.Models;
using POS_System.DatabaseConnection;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace POS_System.Repositories
{
    public class SaleDetailRepository
    {
        public async Task<List<SaleDetail>> GetAllAsync()
        {
            await using var context = new AppDbContext();

            return await context.SalesDetail
                .AsNoTracking()
                .Include(sd => sd.ProductId)
                .Include(sd => sd.SaleId)
                .OrderBy(sd => sd.SaleDetailId)
                .ToListAsync();
        }

        public async Task<SaleDetail?> GetByIdAsync(int saleId)
        {
            await using var context = new AppDbContext();

            return await context.SalesDetail
                .AsNoTracking()
                .FirstOrDefaultAsync(sd => sd.SaleDetailId == saleId);
        }

        public async Task AddAsync(SaleDetail saleDetails)
        {
            await using var context = new AppDbContext();

            context.SalesDetail.Add(saleDetails);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SaleDetail saleDetails)
        {
            await using var context = new AppDbContext();

            context.SalesDetail.Update(saleDetails);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int saleDetailId)
        {
            await using var context = new AppDbContext();

            SaleDetail? saleDetails = await context.SalesDetail.FindAsync(saleDetailId);

            if (saleDetails != null)
            {
                context.SalesDetail.Remove(saleDetails);
                await context.SaveChangesAsync();

            }
        }
    }
}
