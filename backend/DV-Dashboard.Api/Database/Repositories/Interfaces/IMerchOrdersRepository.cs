using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.DTOs.MerchOrders;

namespace DvDashboard.Api.Database.Repositories.Interfaces;

public interface IMerchOrdersRepository
{
    Task AddMerchOrdersAsync(List<MerchOrder> orders);
    Task<MerchOrder> GetMerchOrderByIdAsync(int id);
    Task<List<MerchOrder>> GetAllMerchOrdersAsync(int? skip = null, int? top = null);
    Task<List<MerchOrdersOverviewDto>> GetMerchOrderOverviewAsync();
}
