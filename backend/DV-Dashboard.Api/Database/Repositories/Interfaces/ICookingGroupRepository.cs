using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.Database.Repositories.Interfaces;

public interface ICookingGroupRepository
{
    CookingGroup GetById(Guid id);
    List<CookingGroup> GetAll();
    void Add(CookingGroup cookingGroup);
    void Update(CookingGroup cookingGroup);
    void Delete(Guid id);
}
