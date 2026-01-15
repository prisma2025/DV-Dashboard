using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Database;
using DvDashboard.Api.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Database.Repositories;

public class MerchWaitinglistEntriesRepository : IMerchWaitinglistEntriesRepository
{
    private readonly ApplicationDbContext _context;

    public MerchWaitinglistEntriesRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddWaitinglistEntries(List<WaitinglistEntry> entries)
    {
        _context.WaitinglistEntries.RemoveRange(await _context.WaitinglistEntries.ToListAsync());
        await _context.WaitinglistEntries.AddRangeAsync(entries);

        await _context.SaveChangesAsync();
    }

    public async Task<int> GetNumOfWaitinglistEntriesForItem(int item)
    {
        return await _context.WaitinglistEntries
            .Where(x => x.Item == item)
            .CountAsync();
    }
}
