using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.Database.Repositories.Interfaces;

public interface IDioezesanverbandRepository
{
    Dioezesanverband GetById(int id);
    List<Dioezesanverband> GetAll();
    void Add(Dioezesanverband dv);
    void Update(Dioezesanverband dv);
    void Delete(int id);
}
