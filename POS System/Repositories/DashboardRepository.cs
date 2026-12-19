using POS_System.Models;
using POS_System.DatabaseConnection;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace POS_System.Repositories
{
    public class DashboardRepository
    {
        public async Task<int> GetAllProductCountAsync()
        {
            await using var context = new AppDbContext();
            return await context.Products.CountAsync();
        }

        public async Task<decimal> GetTotalSalesAsync()
        {
            await using var context = new AppDbContext();

            return await context.Sales
                .SumAsync(s => s.TotalSale);
        }

        public async Task<int> GetTotalCustomersAsync()
        {
            await using var context = new AppDbContext();
            return await context.Customers.CountAsync();
        }

        //__________________________________//
        //graph chart
        public async Task<List<SalesSummary>> GetDailySalesAsync(int month, int year)
        {
            await using var context = new AppDbContext();

            return await context.Sales
                .Where(s => s.SaleDate.Month == month && s.SaleDate.Year == year)
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new SalesSummary
                {
                    Date = g.Key,
                    TotalSale = g.Sum(s => s.TotalSale)
                })
                .ToListAsync();
        }

        //doughnut chart
        public async Task<List<CategoryProductSummary>> GetProductCategoryAsync()
        {
            await using var context = new AppDbContext();

            return await context.Categories
                .Select (c => new CategoryProductSummary 
                { 
                    CategoryName = c.CategoryName,
                    TotalProducts = context.Products
                    .Count(p => p.CategoryId == c.CategoryId)
                })
                .ToListAsync();
        }

        public async Task<List<LowStockSummary>> GetLowStockAsync()
        {
            await using var context = new AppDbContext();

            return await context.Products
                .Include(p => p.Category)
                .Where(p => p.QuantityOnHand <= 5)
                .Select (p => new LowStockSummary
                { 
                    ProductName = p.ProductName,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "",
                    ProductId = p.ProductId,
                    QuantityOnHand = p.QuantityOnHand,


                })
                .ToListAsync();
        }


        public async Task<List<RecentSaleSummary>> GetAllRecentSaleAsync()
        {
            await using var context = new AppDbContext();

            return await context.Sales
                .Join(
                    context.Payments,
                    sale => sale.SaleId,
                    payment => payment.SaleId,
                    (sale, payment) => new { sale, payment }
                )
                .Join(
                    context.PaymentMethods,
                    sp => sp.payment.PaymentMethodId,
                    method => method.PaymentMethodId,
                    (sp, method) => new RecentSaleSummary
                    {
                        SaleId = sp.sale.SaleId,
                        DateTime = sp.sale.SaleDate,
                        TotalAmount = sp.sale.TotalSale,
                        PaymentMethod = method.PaymentMethodName
                    }
                )
                .OrderByDescending(s => s.DateTime)
                .ToListAsync();
        }

    }
}
