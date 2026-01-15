using DvDashboard.Api.DTOs.Pretix;

namespace DvDashboard.Api.Services.Interfaces;

public interface IPretixOrdersService
{
    public Task<List<PretixOrder>> GetAllOrdersAsync();
    public Task<PretixOrder> GetOrderByOrderCodeAsync(string orderCode);
    public Task<List<PretixOrder>> GetAllMerchOrdersAsync();
    public Task<List<PretixWaitinglistEntry>> GetAllMerchWaitinglistEntries();
    public Task<List<PretixQuota>> GetAllQuotasAsync();
}
