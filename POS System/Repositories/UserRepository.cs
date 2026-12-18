using POS_System.Models;
using POS_System.DatabaseConnection;
using Microsoft.EntityFrameworkCore;

namespace POS_System.Repositories
{
    public class UserRepository
    {
        public async Task<List<User>> GetAllAsync()
        {
            await using var context = new AppDbContext();

            return await context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            await using var context = new AppDbContext();

            return await context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);

        }

        public async Task AddAsync(User user)
        {
            await using var context = new AppDbContext();

            context.Users.Add(user);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            await using var context = new AppDbContext();

            context.Users.Update(user);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int userId)
        {
            await using var context = new AppDbContext();

            User? user = await context.Users.FindAsync(userId);

            if (user != null)
            {
                context.Users.Remove(user);
                await context.SaveChangesAsync();
            }
        }
    }
}
