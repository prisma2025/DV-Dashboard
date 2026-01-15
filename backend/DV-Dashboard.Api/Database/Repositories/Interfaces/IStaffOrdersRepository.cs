using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.Database.Repositories.Interfaces;

public interface IStaffOrdersRepository
{
    //ProjectStaff
    Task<List<PrismaOrder>> GetAllProjectStaffOrdersAsync(int? skip = null, int? top = null);
    Task<int> CountAllProjectStaffOrdersAsync();
    Task<List<PrismaOrder>> SearchProjectStaffOrdersAsync(string searchTerm, int skip = 0, int top = 0);
    Task<int> CountProjectStaffSearchOrdersAsync( string searchTerm);

    //BarStaff
    Task<List<PrismaOrder>> GetAllBarStaffOrdersAsync(int? skip = null, int? top = null);
    Task<int> CountAllBarStaffOrdersAsync();
    Task<List<PrismaOrder>> SearchBarStaffOrdersAsync(string searchTerm, int skip = 0, int top = 0);
    Task<int> CountBarStaffSearchOrdersAsync(string searchTerm);
    Task<Dictionary<string, int>> GetNumOfOrdersByBar();

    //Team
    Task<List<PrismaOrder>> GetAllTeamOrdersAsync(int? skip = null, int? top = null);
    Task<int> CountAllTeamOrdersAsync();
    Task<List<PrismaOrder>> SearchTeamOrdersAsync(string searchTerm, int skip = 0, int top = 0);
    Task<int> CountTeamSearchOrdersAsync(string searchTerm);

    //Auf-/ Abbauhelfende
    Task<List<PrismaOrder>> GetAllConstructionDismantlingStaffOrdersAsync(int? skip = null, int? top = null);
    Task<int> CountAllConstructionDismantlingStaffOrdersAsync();
    Task<List<PrismaOrder>> SearchConstructionDismantlingStaffOrdersAsync(string searchTerm, int skip = 0, int top = 0);
    Task<int> CountConstructionDismantlingStaffSearchOrdersAsync(string searchTerm);
}
