using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Database;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Database.Repositories;

public class CookingGroupRepository : ICookingGroupRepository
{
    private readonly ApplicationDbContext _context;

    public CookingGroupRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(CookingGroup cookingGroup)
    {
        if (cookingGroup == null) throw new ArgumentNullException(nameof(cookingGroup));

        _context.CookingGroups.Add(cookingGroup);
        _context.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var cookingGroup = _context.CookingGroups.Find(id);
        if (cookingGroup == null) throw new KeyNotFoundException($"No CookingGroup found with ID {id}");

        _context.CookingGroups.Remove(cookingGroup);
        _context.SaveChanges();
    }

    public List<CookingGroup> GetAll()
    {
        return _context.CookingGroups.Include(c => c.Dioezesanverbands).AsNoTracking().ToList();
    }

    public CookingGroup GetById(Guid id)
    {
        var cookingGroup = _context.CookingGroups.Include(c => c.Dioezesanverbands).FirstOrDefault(cg => cg.Id == id);
        if (cookingGroup == null) throw new KeyNotFoundException($"No CookingGroup found with ID {id}");

        return cookingGroup;
    }

    public void Update(CookingGroup cookingGroup)
    {
        if (cookingGroup == null) throw new ArgumentNullException(nameof(cookingGroup));

        var existingGroup = _context.CookingGroups.Include(cg => cg.Dioezesanverbands).FirstOrDefault(cg => cg.Id == cookingGroup.Id);
        
        if (existingGroup == null) throw new KeyNotFoundException($"No CookingGroup found with ID {cookingGroup.Id}");

        _context.Entry(existingGroup).CurrentValues.SetValues(cookingGroup);

        if (cookingGroup.Dioezesanverbands != null)
        {
            var removedDioezesanverbands = existingGroup.Dioezesanverbands.Where(d => !cookingGroup.Dioezesanverbands.Any(c => c.Id == d.Id)).ToList();
            foreach (var removed in removedDioezesanverbands)
            {
                existingGroup.Dioezesanverbands.Remove(removed);
            }

            var addedDioezesanverbands = cookingGroup.Dioezesanverbands.Where(d => !existingGroup.Dioezesanverbands.Any(c => c.Id == d.Id)).ToList();
            foreach (var added in addedDioezesanverbands)
            {
                existingGroup.Dioezesanverbands.Add(added);
            }
        }

        _context.SaveChanges();
    }
}
