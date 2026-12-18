using POS_System.Models;
using POS_System.DatabaseConnection;
using Microsoft.EntityFrameworkCore;

namespace POS_System.Repositories
{
    public class PaymentMethodRepository
    {
        public async Task<List<PaymentMethod>> GetAllAsync()
        { 
            await using var context =  new AppDbContext();

            return await context.PaymentMethods
                .AsNoTracking()
                .OrderBy(x => x.PaymentMethodId)
                .ToListAsync();
        }

        public async Task<PaymentMethod?> GetByIdAsync(int paymentMethodId)
        {
            await using var context = new AppDbContext();

            return await context.PaymentMethods
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PaymentMethodId == paymentMethodId);
        }

        public async Task AddAsync(PaymentMethod payment)
        {
            await using var context = new AppDbContext();
            context.PaymentMethods.Add(payment);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PaymentMethod payment)
        {
            await using var context = new AppDbContext();
            context.PaymentMethods.Update(payment);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int paymentId)
        {
            await using var context = new AppDbContext();

            PaymentMethod? payment = await context.PaymentMethods.FindAsync(paymentId);

            if (payment != null)
            { 
                context.PaymentMethods.Remove(payment);
                await context.SaveChangesAsync();
            }
        }
    }
}
