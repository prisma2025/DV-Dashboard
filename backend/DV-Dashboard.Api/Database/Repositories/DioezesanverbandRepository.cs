using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Database;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Database.Repositories;

public class DioezesanverbandRepository : IDioezesanverbandRepository
{
    private readonly ApplicationDbContext _context;

    public DioezesanverbandRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(Dioezesanverband dv)
    {
        if (dv == null) throw new ArgumentNullException(nameof(dv));

        _context.Dioezesanverbands.Add(dv);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var dv = _context.Dioezesanverbands.Find(id);
        if (dv == null) throw new KeyNotFoundException($"No Dioezesanverband found with ID {id}");

        _context.Dioezesanverbands.Remove(dv);
        _context.SaveChanges();
    }

    public List<Dioezesanverband> GetAll()
    {
        return _context.Dioezesanverbands.ToList();
    }

    public Dioezesanverband GetById(int id)
    {
        var dv = _context.Dioezesanverbands.AsNoTracking().FirstOrDefault(d => d.Id == id);
        if (dv == null) throw new KeyNotFoundException($"No Dioezesanverband found with ID {id}");

        return dv;
    }

    public void Update(Dioezesanverband dv)
    {
        if (dv == null) throw new ArgumentNullException(nameof(dv));

        var existingDv = _context.Dioezesanverbands.Find(dv.Id);
        if (existingDv == null) throw new KeyNotFoundException($"No Dioezesanverband found with ID {dv.Id}");

        _context.Entry(existingDv).CurrentValues.SetValues(dv);
        _context.SaveChanges();
    }
}
