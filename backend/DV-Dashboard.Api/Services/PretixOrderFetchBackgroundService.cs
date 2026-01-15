
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Pretix;
using DvDashboard.Api.DTOs.Pretix.Extensions;
using DvDashboard.Api.Services.Interfaces;

namespace DvDashboard.Api.Services;

public class PretixOrderFetchBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory scopeFactory;

    public PretixOrderFetchBackgroundService(IServiceScopeFactory scopeFactory)
    {
        this.scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while(!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine("[BackgroundService] Fetching Orders started");
            try
            {
                using (var scope = scopeFactory.CreateScope())
                {
                    var pretixOrdersService = scope.ServiceProvider.GetRequiredService<IPretixOrdersService>();
                    var ordersRepo = scope.ServiceProvider.GetRequiredService<IOrdersRepository>();
                    var merchOrdersRepo = scope.ServiceProvider.GetRequiredService<IMerchOrdersRepository>();
                    var merchWaitinglistEntriesRepo = scope.ServiceProvider.GetRequiredService<IMerchWaitinglistEntriesRepository>();
                    var workshopsRepo = scope.ServiceProvider.GetRequiredService<IWorkshopsRepository>();

                    IEnumerable<PretixOrder> orders = await pretixOrdersService.GetAllOrdersAsync();
                    List<PrismaOrder> prismaOrders = orders.ToPrismaOrderList().ToList();

                    await ordersRepo.AddOrdersAsync(prismaOrders);

                    IEnumerable<PretixOrder> rawMerchOrders = await pretixOrdersService.GetAllMerchOrdersAsync();
                    List<MerchOrder> merchOrders = rawMerchOrders.ToMerchOrderList().ToList();

                    await merchOrdersRepo.AddMerchOrdersAsync(merchOrders);

                    IEnumerable<PretixWaitinglistEntry> rawMerchWaitinglistEntries = await pretixOrdersService.GetAllMerchWaitinglistEntries();
                    List<WaitinglistEntry> merchWaitinglist = rawMerchWaitinglistEntries.ToWaitinglistEntryList().ToList();

                    await merchWaitinglistEntriesRepo.AddWaitinglistEntries(merchWaitinglist);

                    IEnumerable<PretixQuota> rawQuotas = await pretixOrdersService.GetAllQuotasAsync();
                    List<Workshop> workshops = rawQuotas.ToWorkshopList().ToList();

                    await workshopsRepo.AddWorkshopsAsync(workshops);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message, "An error occurred while fetching orders.");
            }

            Console.WriteLine("[BackgroundService] Fetching Orders ended");

            await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
        }
    }
}
