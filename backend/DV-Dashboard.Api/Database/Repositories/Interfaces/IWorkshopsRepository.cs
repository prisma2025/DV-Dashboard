using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.Database.Repositories.Interfaces;

public interface IWorkshopsRepository
{
    Task AddWorkshopsAsync(List<Workshop> workshops);
    Task<List<Workshop>> GetAll();
}
