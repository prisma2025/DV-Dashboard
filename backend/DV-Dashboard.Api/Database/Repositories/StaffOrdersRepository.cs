using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.Utils;
using DvDashboard.Database;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Database.Repositories;

public class StaffOrdersRepository : IStaffOrdersRepository
{
    private readonly ApplicationDbContext _context;

    public StaffOrdersRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CountAllBarStaffOrdersAsync()
    {
        return await CountAllForItemType(ItemTypes.BARHELFER);
    }

    public async Task<int> CountAllConstructionDismantlingStaffOrdersAsync()
    {
        return await CountAllForItemType(ItemTypes.AUF_ABBAUHELFER);
    }

    public async Task<int> CountAllProjectStaffOrdersAsync()
    {
        return await CountAllForItemType(ItemTypes.PROJEKTHELFER);
    }

    public async Task<int> CountAllTeamOrdersAsync()
    {
        return await CountAllForItemType(ItemTypes.PROJEKTTEAM);
    }

    private async Task<int> CountAllForItemType(int itemType)
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(r => r.Item == itemType)
            .CountAsync();
    }

    public async Task<int> CountBarStaffSearchOrdersAsync(string searchTerm)
    {
        return await CountSearchOrdersForItemType(searchTerm, ItemTypes.BARHELFER);
    }

    public async Task<int> CountConstructionDismantlingStaffSearchOrdersAsync(string searchTerm)
    {
        return await CountSearchOrdersForItemType(searchTerm, ItemTypes.AUF_ABBAUHELFER);
    }

    public async Task<int> CountProjectStaffSearchOrdersAsync(string searchTerm)
    {
        return await CountSearchOrdersForItemType(searchTerm, ItemTypes.PROJEKTHELFER);
    }

    public async Task<int> CountTeamSearchOrdersAsync(string searchTerm)
    {
        return await CountSearchOrdersForItemType(searchTerm, ItemTypes.PROJEKTTEAM);
    }

    private async Task<int> CountSearchOrdersForItemType(string searchTerm, int itemType)
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(r => r.Item == itemType)
            .Where(o =>
                EF.Functions.Like(o.Code, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Email, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Name, $"%{searchTerm}%") ||
                EF.Functions.Like(o.MembershipNumber, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Group, $"%{searchTerm}%") ||
                EF.Functions.Like(o.GroupOther, $"%{searchTerm}%")
            )
            .CountAsync();
    }

    public async Task<List<PrismaOrder>> GetAllBarStaffOrdersAsync(int? skip = null, int? top = null)
    {
        return await GetAllOrdersForItemType(skip, top, ItemTypes.BARHELFER);
    }

    public async Task<List<PrismaOrder>> GetAllConstructionDismantlingStaffOrdersAsync(int? skip = null, int? top = null)
    {
        return await GetAllOrdersForItemType(skip, top, ItemTypes.AUF_ABBAUHELFER);
    }

    public async Task<List<PrismaOrder>> GetAllProjectStaffOrdersAsync(int? skip = null, int? top = null)
    {
        return await GetAllOrdersForItemType(skip, top, ItemTypes.PROJEKTHELFER);
    }

    public async Task<List<PrismaOrder>> GetAllTeamOrdersAsync(int? skip = null, int? top = null)
    {
        return await GetAllOrdersForItemType(skip, top, ItemTypes.PROJEKTTEAM);
    }

    private async Task<List<PrismaOrder>> GetAllOrdersForItemType(int? skip, int? top, int itemType)
    {
        if (skip == null || top == null)
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(r => r.Item == itemType)
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(r => r.Item == itemType)
                .OrderByDescending(m => m.OrderDate)
                .Skip(skip.Value)
                .Take(Math.Abs(top.Value - skip.Value))
                .ToListAsync();
        }
    }

    public async Task<Dictionary<string, int>> GetNumOfOrdersByBar()
    {
        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(r => r.Item == ItemTypes.BARHELFER)
            .OrderByDescending(m => m.OrderDate)
            .ToListAsync();

        Dictionary<string, int> barOrders = new Dictionary<string, int>();

        foreach(var order in orders)
        {
            if (String.IsNullOrEmpty(order.BarName))
            {
                if (barOrders.ContainsKey("Keine Angabe"))
                    barOrders["Keine Angabe"]++;
                else
                    barOrders["Keine Angabe"] = 1;
            }else if (barOrders.ContainsKey(order.BarName))
            {
                barOrders[order.BarName]++;
            }
            else
            {
                barOrders[order.BarName] = 1;
            }
        }

        var barOrdersSorted = barOrders.OrderBy(bo => bo.Key).ToDictionary();

        return barOrdersSorted;
    }

    public async Task<List<PrismaOrder>> SearchBarStaffOrdersAsync(string searchTerm, int skip = 0, int top = 0)
    {
        return await SearchOrdersByItemType(searchTerm, skip, top, ItemTypes.BARHELFER);
    }

    public async Task<List<PrismaOrder>> SearchConstructionDismantlingStaffOrdersAsync(string searchTerm, int skip = 0, int top = 0)
    {
        return await SearchOrdersByItemType(searchTerm, skip, top, ItemTypes.AUF_ABBAUHELFER);
    }

    public async Task<List<PrismaOrder>> SearchProjectStaffOrdersAsync(string searchTerm, int skip = 0, int top = 0)
    {
        return await SearchOrdersByItemType(searchTerm, skip, top, ItemTypes.PROJEKTHELFER);
    }

    public async Task<List<PrismaOrder>> SearchTeamOrdersAsync(string searchTerm, int skip = 0, int top = 0)
    {
        return await SearchOrdersByItemType(searchTerm, skip, top, ItemTypes.PROJEKTTEAM);
    }

    private async Task<List<PrismaOrder>> SearchOrdersByItemType(string searchTerm, int skip, int top, int itemType)
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(r => r.Item == itemType)
            .Where(o =>
                EF.Functions.Like(o.Code, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Email, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Name, $"%{searchTerm}%") ||
                EF.Functions.Like(o.MembershipNumber, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Group, $"%{searchTerm}%") ||
                EF.Functions.Like(o.GroupOther, $"%{searchTerm}%")
            )
            .OrderByDescending(o => o.OrderDate)
            .Skip(skip)
            .Take(Math.Abs(top - skip))
            .ToListAsync();
    }
}
