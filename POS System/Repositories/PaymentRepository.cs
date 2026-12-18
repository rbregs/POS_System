using POS_System.Models;
using POS_System.DatabaseConnection;
using Microsoft.EntityFrameworkCore;

namespace POS_System.Repositories
{
    public class PaymentRepository
    {
        public async Task<List<Payment>> GetAllAsync()
        { 
            await using var context = new AppDbContext();

            return await context.Payment
                .AsNoTracking()
                .OrderBy(p => p.PaymentId)
                .ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(int paymentId)
        {
            await using var context = new AppDbContext();

            return await context.Payment
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);
        }

        public async Task AddAsync(Payment payment)
        {
            await using var context = new AppDbContext();

            context.Payment.Add(payment);
            await context.SaveChangesAsync();

        }

        public async Task UpdateAsync(Payment payment)
        {
            await using var context = new AppDbContext();

            context.Payment.Update(payment);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int paymentId)
        {
            await using var context = new AppDbContext();

            Payment? payment = await context.Payment.FindAsync(paymentId);
            if (payment != null)
            {
                context.Payment.Remove(payment);
                await context.SaveChangesAsync();
            }
        }
    }
}
