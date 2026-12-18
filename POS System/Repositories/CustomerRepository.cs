using Microsoft.EntityFrameworkCore;
using POS_System.DatabaseConnection;
using POS_System.Models;
using System.Runtime.InteropServices;

namespace POS_System.Repositories
{
    public class CustomerRepository
    {

        public async Task<List<Customer>> GetAllAsync()
        {
            await using var context = new AppDbContext();

            return await context.Customers
                .AsNoTracking()
                .OrderBy(c => c.CustomerId)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int customerId)
        { 
            await using var context = new AppDbContext();

            return await context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        public async Task UpdateAsync(Customer customer)
        {
            await using var context = new AppDbContext();

            context.Customers.Update(customer);
            await context.SaveChangesAsync();
        }

        public async Task AddAsync(Customer customer)
        {
            await using var context = new AppDbContext();
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int customerId)
        {
            await using var context = new AppDbContext();

            Customer? customer = await context.Customers.FindAsync(customerId);
            if (customer != null) 
            {
                context.Customers.Remove(customer);
                await context.SaveChangesAsync();
            }
        }
    }
}