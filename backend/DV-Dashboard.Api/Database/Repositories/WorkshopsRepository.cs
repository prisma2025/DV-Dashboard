using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Database;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Database.Repositories;

public class WorkshopsRepository : IWorkshopsRepository
{
    private readonly ApplicationDbContext _context;

    public WorkshopsRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task AddWorkshopsAsync(List<Workshop> workshops)
    {
        _context.Workshops.RemoveRange(await _context.Workshops.ToListAsync());
        await _context.Workshops.AddRangeAsync(workshops);

        await _context.SaveChangesAsync();
    }

    public async Task<List<Workshop>> GetAll()
    {
        var workshops = await _context.Workshops.ToListAsync();
        return workshops;
    }
}
