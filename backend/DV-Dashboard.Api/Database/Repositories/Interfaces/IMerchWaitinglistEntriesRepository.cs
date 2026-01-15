using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.Database.Repositories.Interfaces;

public interface IMerchWaitinglistEntriesRepository
{
    Task AddWaitinglistEntries(List<WaitinglistEntry> entries);
    Task<int> GetNumOfWaitinglistEntriesForItem(int item);
}
