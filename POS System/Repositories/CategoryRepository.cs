using POS_System.Models;
using POS_System.DatabaseConnection;
using Microsoft.EntityFrameworkCore;
namespace POS_System.Repositories
{
    public class CategoryRepository
    {
        public async Task<List<Category>> GetAllAsync()
        {
            await using var context = new AppDbContext();
            return await context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int categoryId)
        {
            await using var context = new AppDbContext();
            return await context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        }

        public async Task AddAsync(Category category)
        {
            await using var context = new AppDbContext();
            context.Categories.Add(category);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            await using var context = new AppDbContext();
            context.Categories.Update(category);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int categoryId)
        {
            await using var context = new AppDbContext();
            Category? category = await context.Categories.FindAsync(categoryId);
            if (category != null)
            {
                context.Categories.Remove(category);
                await context.SaveChangesAsync();
            }
        }

    }
}
