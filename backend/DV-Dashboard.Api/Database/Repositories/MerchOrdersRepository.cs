using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.MerchOrders;
using DvDashboard.Api.Utils;
using DvDashboard.Database;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Database.Repositories;

public class MerchOrdersRepository : IMerchOrdersRepository
{
    private readonly ApplicationDbContext _context;

    public MerchOrdersRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddMerchOrdersAsync(List<MerchOrder> orders)
    {
        _context.MerchOrders.RemoveRange(await _context.MerchOrders.ToListAsync());
        await _context.MerchOrders.AddRangeAsync(orders);

        await _context.SaveChangesAsync();
    }

    public async Task<List<MerchOrder>> GetAllMerchOrdersAsync(int? skip = null, int? top = null)
    {
        if (skip == null || top == null)
        {
            return await _context.MerchOrders
                .Where(o => o.Status != "c" && o.Status != "e")
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
        }
        else
        {
            return await _context.MerchOrders
                .Where(o => o.Status != "c" && o.Status != "e")
                .OrderByDescending(m => m.OrderDate)
                .Skip(skip.Value)
                .Take(Math.Abs(top.Value - skip.Value))
                .ToListAsync();
        }
    }

    public async Task<MerchOrder> GetMerchOrderByIdAsync(int id)
    {
        return await _context.MerchOrders.FindAsync(id);
    }

    public async Task<List<MerchOrdersOverviewDto>> GetMerchOrderOverviewAsync()
    {
        return await _context.MerchOrders
            .Where(o => o.Status != "c" && o.Status != "e")
            .GroupBy(order => new { order.ArticleName, order.VariationName, order.BelongsToPackage })
            .Select(group => new MerchOrdersOverviewDto
            {
                ArticleName = group.Key.ArticleName,
                VariationName = group.Key.VariationName,
                BelongsToPackage = group.Key.BelongsToPackage,
                OrderCount = group.Count()
            })
            .ToListAsync();
    }
}
