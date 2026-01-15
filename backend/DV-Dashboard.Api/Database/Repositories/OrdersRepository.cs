using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Orders;
using DvDashboard.Api.DTOs.Stats;
using DvDashboard.Api.Utils;
using DvDashboard.Database;
using Microsoft.EntityFrameworkCore;
namespace DvDashboard.Api.Database.Repositories;

public class OrdersRepository : IOrdersRepository
{
    private readonly ApplicationDbContext _context;

    public OrdersRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddOrdersAsync(List<PrismaOrder> orders)
    {
        _context.Orders.RemoveRange(await _context.Orders.ToListAsync());
        await _context.Orders.AddRangeAsync(orders);

        await _context.SaveChangesAsync();
    }

    public async Task<List<PrismaOrder>> GetAllForDVAsync(int dvId)
    {
        var orders = await _context.Orders
            .Where(o => o.DioezesanverbandId == dvId)
            .Where(o => o.Status != "c" && o.Status != "e")
            .ToListAsync();
        return orders;
    }

    public async Task<PrismaOrder> GetOrderByIdAsync(int id)
    {
        return await _context.Orders.FindAsync(id);
    }

    public async Task<List<PrismaOrder>> GetAllOrdersAsync(int? skip = null, int? top = null)
    {
        if(skip == null || top == null)
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .OrderByDescending(m => m.OrderDate)
                .Skip(skip.Value)
                .Take(Math.Abs(top.Value - skip.Value))
                .ToListAsync();
        }
    }

    public async Task<List<PrismaOrder>> GetAllCheckedInOrdersAsync()
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(o => o.IsCheckedIn)
            .OrderByDescending(m => m.OrderDate)
            .ToListAsync();
    }

    public async Task<List<PrismaOrder>> GetAllForMultipleDvsAsync(List<int> dvIds, List<int>? barIds = null, int? skip = null, int? top = null)
    {
        if (barIds == null)
            barIds = new List<int>();

        if (skip == null || top == null)
        {
            return await _context.Orders
                .Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value)))
                .Where(o => o.Status != "c" && o.Status != "e")
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value)))
                .Where(o => o.Status != "c" && o.Status != "e")
                .OrderByDescending(m => m.OrderDate)
                .Skip(skip.Value)
                .Take(Math.Abs(top.Value - skip.Value))
                .ToListAsync();
        }
    }

    public async Task<int> CountAllAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        if (startDate.HasValue)
            startDate = DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc);
        if (endDate.HasValue)
            endDate = DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc);

        if (!startDate.HasValue || !endDate.HasValue)
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .CountAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                .CountAsync();
        }
    }

    public async Task<int> CountAllForMultipleDvsAsync(List<int> dvIds, List<int>? barIds, DateTime? startDate = null, DateTime? endDate = null)
    {
        if (startDate.HasValue)
            startDate = DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc);
        if (endDate.HasValue)
            endDate = DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc);

        var result = 0;

        if (startDate == null || endDate == null)
        {
            result = await _context.Orders
                .Where(o => dvIds.Contains(o.DioezesanverbandId))
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(o => ItemTypes.FUER_DIOEZESE.Contains(o.Item))
                .CountAsync();

            if (barIds != null)
            {
                result += await _context.Orders
                    .Where(o => o.BarId != null && barIds.Contains(o.BarId.Value))
                    .Where(o => o.Status != "c" && o.Status != "e")
                    .CountAsync();
            }
        }
        else
        {
            result = await _context.Orders
                .Where(o => dvIds.Contains(o.DioezesanverbandId))
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(o => ItemTypes.FUER_DIOEZESE.Contains(o.Item))
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                .CountAsync();
       
            if (barIds != null)
            {
                result += await _context.Orders
                    .Where(o => o.BarId != null && barIds.Contains(o.BarId.Value))
                    .Where(o => o.Status != "c" && o.Status != "e")
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                    .CountAsync();
            }
        }

        return result;
    }

    public async Task<List<PrismaOrder>> SearchOrdersAsync(List<int>? dvIds, string searchTerm, List<int>? barIds = null, int skip = 0, int top = 0)
    {
        var query = _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e");

        if ((dvIds != null && dvIds.Any()) && (barIds != null && barIds.Any()))
        {
            query = query.Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value)));
        }
        else if (dvIds != null && dvIds.Any())
        {
            query = query.Where(o => dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item));
        }
        else if (barIds != null && barIds.Any())
        {
            query = query.Where(o => o.BarId != null && barIds.Contains(o.BarId.Value));
        }

        return await query.Where(o =>
            EF.Functions.Like(o.Code, $"%{searchTerm}%") ||
            EF.Functions.Like(o.Email, $"%{searchTerm}%") ||
            EF.Functions.Like(o.Name, $"%{searchTerm}%") ||
            EF.Functions.Like(o.MembershipNumber, $"%{searchTerm}%") ||
            EF.Functions.Like(o.Group, $"%{searchTerm}%") ||
            EF.Functions.Like(o.GroupOther, $"%{searchTerm}%"))
            .OrderByDescending(o => o.OrderDate)
            .Skip(skip)
            .Take(Math.Abs(top - skip))
            .ToListAsync();
    }

    public async Task<int> CountSearchOrdersAsync(List<int>? dvIds, string searchTerm, List<int>? barIds = null)
    {
        if (dvIds == null)
        {
            dvIds = new List<int>();
        }
        if (barIds == null)
        {
            barIds = new List<int>();
        }

        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value)))
            .Where(o =>
                EF.Functions.Like(o.Code, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Email, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Name, $"%{searchTerm}%") ||
                EF.Functions.Like(o.MembershipNumber, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Group, $"%{searchTerm}%") ||
                EF.Functions.Like(o.GroupOther, $"%{searchTerm}%"))
            .CountAsync();
    }

    public async Task<int> CountAllForDvsAndItemAsync(List<int>? dvIds, List<int>? barIds, List<int> itemIds)
    {
        int result = 0;

        if(dvIds != null && dvIds.Any())
        {
            result += await _context.Orders
                .Where(o => dvIds.Contains(o.DioezesanverbandId))
                .Where(o => itemIds.Contains(o.Item))
                .Where(o => o.Status != "c" && o.Status != "e")
                .CountAsync();
        }

        if(barIds != null && barIds.Any())
        {
            result += await _context.Orders
                .Where(o => o.BarId != null && barIds.Contains(o.BarId.Value))
                .Where(o => o.Status != "c" && o.Status != "e")
                .CountAsync();
        }

        return result;
    }

    public async Task<int> CountAllCheckedInForDvsAndItemAsync(List<int>? dvIds, List<int>? barIds, List<int>? itemIds)
    {
        int result = 0;

        if(itemIds == null)
        {
            if (dvIds != null && dvIds.Any())
            {
                result = await _context.Orders
                    .Where(o => dvIds.Contains(o.DioezesanverbandId))
                    .Where(o => o.Status != "c" && o.Status != "e")
                    .Where(o => ItemTypes.FUER_DIOEZESE.Contains(o.Item))
                    .Where(o => o.IsCheckedIn)
                    .CountAsync();
            }

            if (barIds != null && barIds.Any())
            {
                result += await _context.Orders
                    .Where(o => o.BarId != null && barIds.Contains(o.BarId.Value))
                    .Where(o => o.Status != "c" && o.Status != "e")
                    .Where(o => o.IsCheckedIn)
                    .CountAsync();
            }
        }
        else
        {
            if (dvIds != null && dvIds.Any())
            {
                result += await _context.Orders
                    .Where(o => dvIds.Contains(o.DioezesanverbandId))
                    .Where(o => itemIds.Contains(o.Item))
                    .Where(o => o.Status != "c" && o.Status != "e")
                    .Where(o => o.IsCheckedIn)
                    .CountAsync();
            }

            if (barIds != null && barIds.Any())
            {
                result += await _context.Orders
                    .Where(o => o.BarId != null && barIds.Contains(o.BarId.Value))
                    .Where(o => o.Status != "c" && o.Status != "e")
                    .Where(o => o.IsCheckedIn)
                    .CountAsync();
            }
        }

        return result;
    }

    public async Task<int> CountAllForItemsAsync(List<int> itemIds)
    {
        return await _context.Orders
            .Where(o => itemIds.Contains(o.Item))
            .Where(o => o.Status != "c" && o.Status != "e")
            .CountAsync();
    }

    public async Task<int> CountAllCheckedInForItemsAsync(List<int>? itemIds)
    {
        if(itemIds == null)
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(o => o.IsCheckedIn)
                .CountAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => itemIds.Contains(o.Item))
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(o => o.IsCheckedIn)
                .CountAsync();
        }
    }

    public async Task<Dictionary<DateTime, int>> GetOrdersByDayAsync()
    {
        var firstOrderDate = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .OrderBy(o => o.OrderDate)
            .Select(o => o.OrderDate.Date)
            .FirstOrDefaultAsync();

        if (firstOrderDate == default)
        {
            return new Dictionary<DateTime, int>();
        }

        var lastOrderDate = DateTime.UtcNow.Date;

        var dateRange = Enumerable.Range(0, (lastOrderDate - firstOrderDate).Days + 1)
            .Select(offset => firstOrderDate.AddDays(offset))
            .ToList();

        var ordersByDay = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Date, g => g.Count);

        var result = dateRange.ToDictionary(
            date => date,
            date => ordersByDay.ContainsKey(date) ? ordersByDay[date] : 0
        );

        return result;
    }

    public async Task<Dictionary<DateTime, int>> GetOrdersByDayForDvsAsync(List<int> dvIds, List<int>? barIds)
    {
        if (dvIds == null)
        {
            dvIds = new List<int>();
        }

        if(barIds == null)
        {
            barIds = new List<int>();
        }

        var firstOrderDate = await _context.Orders
            .Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value)))
            .Where(o => o.Status != "c" && o.Status != "e")
            .OrderBy(o => o.OrderDate)
            .Select(o => o.OrderDate.Date)
            .FirstOrDefaultAsync();

        if (firstOrderDate == default)
        {
            return new Dictionary<DateTime, int>();
        }

        var lastOrderDate = DateTime.UtcNow.Date;

        var dateRange = Enumerable.Range(0, (lastOrderDate - firstOrderDate).Days + 1)
            .Select(offset => firstOrderDate.AddDays(offset))
            .ToList();

        var ordersByDay = await _context.Orders
            .Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value)))
            .Where(o => o.Status != "c" && o.Status != "e")
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Date, g => g.Count);

        var result = dateRange.ToDictionary(
            date => date,
            date => ordersByDay.ContainsKey(date) ? ordersByDay[date] : 0
        );

        return result;
    }

    public async Task<Dictionary<string, int>> GetAllDietaryRules(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false)
    {
        var query = GetOrdersForDvIdsBarIds(dvIds, barIds, includeProjektTeamAndHelpers);
        query = query.Where(o => o.Allergies != null || !string.IsNullOrEmpty(o.AllergiesOthers));
        var orders = await query.ToListAsync();

        var dietaryRulesCount = new Dictionary<string, int>();
        foreach (var order in orders)
        {
            if (!string.IsNullOrEmpty(order.DietaryRule))
            {
                if (dietaryRulesCount.ContainsKey(order.DietaryRule))
                {
                    dietaryRulesCount[order.DietaryRule]++;
                }
                else
                {
                    dietaryRulesCount[order.DietaryRule] = 1;
                }
            }
        }


        var sortedDietaryRulesCount = dietaryRulesCount
            .OrderByDescending(x => x.Value)
            .ToDictionary(x => x.Key, x => x.Value);

        return sortedDietaryRulesCount;
    }

    public async Task<Dictionary<string, int>> GetAllAllergiesAsync(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false)
    {
        var query = GetOrdersForDvIdsBarIds(dvIds, barIds, includeProjektTeamAndHelpers);
        query = query.Where(o => o.Allergies != null || !string.IsNullOrEmpty(o.AllergiesOthers));
        var orders = await query.ToListAsync();

        var allergiesCount = new Dictionary<string, int>();

        foreach (var order in orders)
        {
            if (order.Allergies != null)
            {
                foreach (var allergy in order.Allergies)
                {
                    if (allergiesCount.ContainsKey(allergy))
                    {
                        allergiesCount[allergy]++;
                    }
                    else
                    {
                        allergiesCount[allergy] = 1;
                    }
                }
            }

            if (!string.IsNullOrEmpty(order.AllergiesOthers))
            {
                if (allergiesCount.ContainsKey(order.AllergiesOthers))
                {
                    allergiesCount[order.AllergiesOthers]++;
                }
                else
                {
                    allergiesCount[order.AllergiesOthers] = 1;
                }
            }
        }

        var sortedAllergiesCount = allergiesCount
            .OrderByDescending(x => x.Value)
            .ToDictionary(x => x.Key, x => x.Value);

        return sortedAllergiesCount;
    }

    public async Task<Dictionary<string, int>> GetAllFoodTypesAsync(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false)
    {
        var query = GetOrdersForDvIdsBarIds(dvIds, barIds, includeProjektTeamAndHelpers);
        query = query.Where(o => o.FoodType != null);
        var orders = await query.ToListAsync();

        var foodTypeCount = new Dictionary<string, int>();

        var foodTypeMapping = new Dictionary<string, string>
        {
            { "Omnivore (Everything)", "Omnivor (Alles)" },
            { "Vegetarian", "Vegetarisch" }
        };

        foreach (var order in orders)
        {
            if (!string.IsNullOrEmpty(order.FoodType))
            {
                var normalizedFoodType = foodTypeMapping.ContainsKey(order.FoodType)
                    ? foodTypeMapping[order.FoodType]
                    : order.FoodType;

                if (foodTypeCount.ContainsKey(normalizedFoodType))
                {
                    foodTypeCount[normalizedFoodType]++;
                }
                else
                {
                    foodTypeCount[normalizedFoodType] = 1;
                }
            }
        }

        var sortedFoodTypeCount = foodTypeCount
            .OrderByDescending(x => x.Value)
            .ToDictionary(x => x.Key, x => x.Value);

        return sortedFoodTypeCount;
    }

    public async Task<Dictionary<string, int>> GetAllByGroupsAsync(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false)
    {
        var query = GetOrdersForDvIdsBarIds(dvIds, barIds, includeProjektTeamAndHelpers);
        var orders = await query.ToListAsync();
        var groupsCount = new Dictionary<string, int>();

        foreach (var order in orders)
        {
            var group = "keine Angabe";

            if (!string.IsNullOrEmpty(order.Group))
            {
                group = order.Group;
            }
            else if (!string.IsNullOrEmpty(order.GroupOther))
            {
                group = order.GroupOther;
            }

            if (groupsCount.ContainsKey(group))
            {
                groupsCount[group]++;
            }
            else
            {
                groupsCount[group] = 1;
            }
        }

        var sortedGroupCount = groupsCount.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

        return sortedGroupCount;
    }

    private IQueryable<PrismaOrder> GetOrdersForDvIdsBarIds(List<int>? dvIds, List<int>? barIds, bool includeProjektTeamAndHelpers)
    {
        var query = _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .AsQueryable();

        if (dvIds != null && dvIds.Any() && barIds == null)
        {
            if (includeProjektTeamAndHelpers)
            {
                query = query.Where(o => (o.Item == ItemTypes.PROJEKTTEAM || o.Item == ItemTypes.PROJEKTHELFER) || (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)));
            }
            else
            {
                query = query.Where(o => dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item));
            }
        }
        else if (dvIds != null && dvIds.Any() && barIds != null && barIds.Any())
        {
            if (includeProjektTeamAndHelpers)
            {
                query = query.Where(o => (o.Item == ItemTypes.PROJEKTTEAM || o.Item == ItemTypes.PROJEKTHELFER) || (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value) && o.Item == ItemTypes.BARHELFER));
            }
            else
            {
                query = query.Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value) && o.Item == ItemTypes.BARHELFER));
            }
        }
        else if (barIds != null && barIds.Any())
        {
            if (includeProjektTeamAndHelpers)
            {
                query = query.Where(o => o.Item == ItemTypes.PROJEKTTEAM || o.Item == ItemTypes.PROJEKTHELFER || (o.BarId != null && barIds.Contains(o.BarId.Value) && o.Item == ItemTypes.BARHELFER));
            }
            else
            {
                query = query.Where(o => o.BarId != null && barIds.Contains(o.BarId.Value) && o.Item == ItemTypes.BARHELFER);
            }
        }

        return query;
    }

    public async Task<Dictionary<string, int>> GetAllByDvsAsync()
    {
        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .ToListAsync();

        var dioezesanverbands = await _context.Dioezesanverbands
            .ToListAsync();

        var dioezesanverbandOrderCounts = orders
            .GroupBy(o => o.DioezesanverbandId)
            .Join(
                dioezesanverbands,
                group => group.Key,
                dioezesanverband => dioezesanverband.Id,
                (group, dioezesanverband) => new
                {
                    DioezesanverbandName = dioezesanverband.Name,
                    OrderCount = group.Count()
                }
            )
            .ToDictionary(x => x.DioezesanverbandName, x => x.OrderCount);

        var sortedDvCount = dioezesanverbandOrderCounts.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

        return sortedDvCount;
    }

    public async Task<Dictionary<string, CookingGroupStats>> GetAllByCookingGroupsAsync()
    {
        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .ToListAsync();

        var cookingGroups = await _context.CookingGroups
            .Include(cg => cg.Dioezesanverbands)
            .ToListAsync();

        var cookingGroupStats = new Dictionary<string, CookingGroupStats>();

        foreach (var cg in cookingGroups)
        {
            var groupOrders = new List<PrismaOrder>();

            if (cg.IncludeProjektTeamAndHelpers)
            {
                groupOrders = orders.Where(o => (o.Item == ItemTypes.PROJEKTHELFER || o.Item == ItemTypes.PROJEKTTEAM) || (ItemTypes.FUER_DIOEZESE.Contains(o.Item) && cg.Dioezesanverbands.Any(dv => dv.Id == o.DioezesanverbandId))).ToList();
            }
            else
            {
                groupOrders = orders.Where(o => cg.Dioezesanverbands.Any(dv => dv.Id == o.DioezesanverbandId)).ToList();
            }

            if (groupOrders.Any())
            {
                cookingGroupStats[cg.Name] = CalculatePresence(groupOrders);
            }
        }

        var sortedCookingGroupStats = cookingGroupStats
            .OrderBy(x => x.Key)
            .ToDictionary(x => x.Key, x => x.Value);

        return sortedCookingGroupStats;
    }

    private static CookingGroupStats CalculatePresence(List<PrismaOrder> orders)
    {
        var stats = new CookingGroupStats();

        stats.NumOfDvParticipants = orders.Count(o => ItemTypes.FUER_DIOEZESE.Contains(o.Item));
        stats.NumOfBarHelpers = orders.Count(o => o.Item == ItemTypes.BARHELFER);
        stats.NumOfProjectTeamAndHelpers = orders.Count(o => o.Item == ItemTypes.PROJEKTHELFER || o.Item == ItemTypes.PROJEKTTEAM);
        stats.NumParticipantsAndHelpersTotal = orders.Count();
        stats.PresenceDayStats = new();

        foreach (var order in orders)
        {
            if (order.DateOfArrival == DateTime.MinValue || order.DateOfDeparture == DateTime.MinValue)
            {
                continue;
            }

            for (var date = order.DateOfArrival.Date; date <= order.DateOfDeparture.Date; date = date.AddDays(1))
            {
                var dateOnly = DateOnly.FromDateTime(date);
                if (!stats.PresenceDayStats.ContainsKey(dateOnly))
                {
                    stats.PresenceDayStats[dateOnly] = new PresenceDayStats();
                }

                var dayStats = stats.PresenceDayStats[dateOnly];
                switch (order.FoodType)
                {
                    case "Omnivore (Everything)":
                    case "Omnivor (Alles)":
                        dayStats.OmnivorePresent++;
                        break;
                    case "Vegetarian":
                    case "Vegetarisch":
                        dayStats.VegetarianPresent++;
                        break;
                    case "Vegan":
                        dayStats.VeganPresent++;
                        break;
                }
            }
        }

        return stats;
    }

    public int GetNumOfOrdersWithAllergies(List<int>? dvIds = null, List<int>? barIds = null)
    {
        var query = _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(o => o.HasAllergiesOrDietaryRules)
            .AsQueryable();

        if (dvIds != null && dvIds.Any() && (barIds == null || !barIds.Any()))
        {
            query = query.Where(o => dvIds.Contains(o.DioezesanverbandId))
                .Where(o => ItemTypes.FUER_DIOEZESE.Contains(o.Item));
        }
        else if (dvIds != null && dvIds.Any() && (barIds != null && barIds.Any()))
        {
            query = query.Where(o => (dvIds.Contains(o.DioezesanverbandId) && ItemTypes.FUER_DIOEZESE.Contains(o.Item)) || (o.BarId != null && barIds.Contains(o.BarId.Value)));
        }
        else if((dvIds == null || !dvIds.Any()) && (barIds != null && barIds.Any()))
        {
            query = query.Where(o => o.BarId != null && barIds.Contains(o.BarId.Value));
        }

        var count = query.Count();

        return count;
    }

    public async Task<Dictionary<string, int>> GetAllStaffAllergiesAsync()
    {
        var ordersWithAllergies = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e" &&
                        (o.Item == ItemTypes.PROJEKTHELFER || o.Item == ItemTypes.PROJEKTTEAM) &&
                        (o.Allergies != null || !string.IsNullOrEmpty(o.AllergiesOthers)))
            .Select(o => new
            {
                o.Allergies,
                o.AllergiesOthers
            })
            .ToListAsync();

        var allergiesList = ordersWithAllergies
            .SelectMany(o => o.Allergies != null
                             ? o.Allergies.Append(o.AllergiesOthers ?? string.Empty)
                             : new[] { o.AllergiesOthers ?? string.Empty })
            .Where(allergy => !string.IsNullOrEmpty(allergy));

        var allergiesCount = allergiesList
            .GroupBy(allergy => allergy)
            .ToDictionary(g => g.Key, g => g.Count());

        return allergiesCount;
    }

    public async Task<Dictionary<string, int>> GetAllStaffFoodTypesAsync()
    {
        var foodTypeMapping = new Dictionary<string, string>
        {
            { "Omnivore (Everything)", "Omnivor (Alles)" },
            { "Vegetarian", "Vegetarisch" }
        };

        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e" &&
                        (o.Item == ItemTypes.PROJEKTHELFER || o.Item == ItemTypes.PROJEKTTEAM) &&
                        !string.IsNullOrEmpty(o.FoodType))
            .ToListAsync();

        var foodTypeCount = orders
            .Select(o => foodTypeMapping.TryGetValue(o.FoodType, out var mappedType) ? mappedType : o.FoodType)
            .GroupBy(foodType => foodType)
            .Select(g => new { FoodType = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToDictionary(x => x.FoodType, x => x.Count);

        return foodTypeCount;
    }

    public async Task<Dictionary<string, int>> GetAllStaffDietaryRules()
    {
        var dietaryRulesCount = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e" 
                    && (o.Item == ItemTypes.PROJEKTHELFER || o.Item == ItemTypes.PROJEKTTEAM) &&
                    (o.Allergies != null || !string.IsNullOrEmpty(o.AllergiesOthers)) &&
                    !string.IsNullOrEmpty(o.DietaryRule))
            .GroupBy(o => o.DietaryRule)
            .Select(g => new { DietaryRule = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToDictionaryAsync(x => x.DietaryRule, x => x.Count);

        return dietaryRulesCount;
    }

    public async Task<List<PrismaOrder>> GetOrdersWithSpecialFood(int? skip = null, int? top = null)
    {
        if (skip == null || top == null)
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e" 
                    && (o.HasAllergiesOrDietaryRules || o.ToBeContactedForFoodReasons))
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e" 
                    && (o.HasAllergiesOrDietaryRules || o.ToBeContactedForFoodReasons))
                .OrderByDescending(m => m.OrderDate)
                .Skip(skip.Value)
                .Take(Math.Abs(top.Value - skip.Value))
                .ToListAsync();
        }
    }

    public async Task<int> GetNumOrdersWithSpecialFood()
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e" && (o.HasAllergiesOrDietaryRules || o.ToBeContactedForFoodReasons))
            .OrderByDescending(m => m.OrderDate)
            .CountAsync();
    }

    public async Task<List<PrismaOrder>> GetOrdersWithSkills(int? skip = null, int? top = null)
    {
        if (skip == null || top == null)
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e" && (o.WantToSpreadMyDiversity == "Ja" || o.WantToSpreadMyDiversity == "Vielleicht"))
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e" && (o.WantToSpreadMyDiversity == "Ja" || o.WantToSpreadMyDiversity == "Vielleicht"))
                .OrderByDescending(m => m.OrderDate)
                .Skip(skip.Value)
                .Take(Math.Abs(top.Value - skip.Value))
                .ToListAsync();
        }
    }

    public async Task<int> GetNumOrdersWithSkills()
    {
        return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e" && (o.WantToSpreadMyDiversity == "Ja" || o.WantToSpreadMyDiversity == "Vielleicht"))
                .OrderByDescending(m => m.OrderDate)
                .CountAsync();
    }

    public async Task<List<PrismaOrder>> GetAllForItemTypesAsync(List<int> itemIds)
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e" && itemIds.Contains(o.Item))
            .OrderBy(o => o.DioezesanverbandId)
            .ToListAsync();
    }

    public async Task<List<PrismaOrder>> GetOrdersByDayPresent(DateTime day)
    {
        DateTime dayStart = DateTime.SpecifyKind(new DateTime(day.Year, day.Month, day.Day, 0, 0, 0), DateTimeKind.Utc);
        DateTime dayEnd = DateTime.SpecifyKind(new DateTime(day.Year, day.Month, day.Day, 23, 59, 59), DateTimeKind.Utc);

        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(o => o.DateOfArrival <= dayEnd && o.DateOfDeparture >= dayStart)
            .ToListAsync();
    }

    public async Task<Dictionary<DateOnly, Dictionary<int, int>>> GetNumForItemAndArrivalDate()
    {
        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .OrderBy(o => o.DateOfArrival)
            .ToListAsync();

        var result = new Dictionary<DateOnly, Dictionary<int,int>>();

        foreach(var order in orders)
        {
            var dateOfArrival = new DateOnly(order.DateOfArrival.Year, order.DateOfArrival.Month, order.DateOfArrival.Day);

            if (!result.Keys.Contains(dateOfArrival))
            {
                result.Add(dateOfArrival, new Dictionary<int, int>());
            }    
                
            if (result[dateOfArrival].Keys.Contains(order.Item))
            {
                result[dateOfArrival][order.Item]++;
            }
            else
            {
                result[dateOfArrival][order.Item] = 1;
            }
        }

        var orderedResult = result.OrderBy(r => r.Key).ToDictionary();

        return orderedResult;
    }

    public async Task<Dictionary<DateOnly, Dictionary<int, int>>> GetNumForItemAndDepartureDate()
    {
        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .OrderBy(o => o.DateOfArrival)
            .ToListAsync();

        var result = new Dictionary<DateOnly, Dictionary<int, int>>();

        foreach (var order in orders)
        {
            var dateOfDeparture = new DateOnly(order.DateOfDeparture.Year, order.DateOfDeparture.Month, order.DateOfDeparture.Day);

            if (!result.Keys.Contains(dateOfDeparture))
            {
                result.Add(dateOfDeparture, new Dictionary<int, int>());
            }

            if (result[dateOfDeparture].Keys.Contains(order.Item))
            {
                result[dateOfDeparture][order.Item]++;
            }
            else
            {
                result[dateOfDeparture][order.Item] = 1;
            }
        }

        var orderedResult = result.OrderBy(r => r.Key).ToDictionary();

        return orderedResult;
    }

    public async Task<Dictionary<DateOnly, Dictionary<int, int>>> GetNumForItemAndPresenceDates()
    {
        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .OrderBy(o => o.DateOfArrival)
            .ToListAsync();

        var result = new Dictionary<DateOnly, Dictionary<int, int>>();

        foreach (var order in orders)
        {
            var dateOfArrival = new DateOnly(order.DateOfArrival.Year, order.DateOfArrival.Month, order.DateOfArrival.Day);
            var dateOfDeparture = new DateOnly(order.DateOfDeparture.Year, order.DateOfDeparture.Month, order.DateOfDeparture.Day);

            for (DateOnly date = dateOfArrival; date <= dateOfDeparture; date = date.AddDays(1))
            {
                if (!result.Keys.Contains(date))
                {
                    result.Add(date, new Dictionary<int, int>());
                }

                if (result[date].Keys.Contains(order.Item))
                {
                    result[date][order.Item]++;
                }
                else
                {
                    result[date][order.Item] = 1;
                }
            }
        }

        var orderedResult = result.OrderBy(r => r.Key).ToDictionary();

        return orderedResult;
    }

    public async Task<Dictionary<DateOnly, Dictionary<string, Dictionary<int, int>>>> GetNumForItemAndMealPresence(List<int>? excludedDvIds = null, List<int>? excludedBarIds = null)
    {
        var orders = await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e" &&
                        !((o.Item == 20 && excludedBarIds != null && o.BarId != null && excludedBarIds.Contains(o.BarId.Value)) ||
                          (o.Item == 23 && excludedDvIds != null && excludedDvIds.Contains(o.DioezesanverbandId))))
            .OrderBy(o => o.DateOfArrival)
            .ToListAsync();

        var result = new Dictionary<DateOnly, Dictionary<string, Dictionary<int, int>>>();

        foreach (var order in orders)
        {
            var arrival = new DateOnly(order.DateOfArrival.Year, order.DateOfArrival.Month, order.DateOfArrival.Day);
            var departure = new DateOnly(order.DateOfDeparture.Year, order.DateOfDeparture.Month, order.DateOfDeparture.Day);
            var item = order.Item;

            for (DateOnly date = arrival; date <= departure; date = date.AddDays(1))
            {
                if (!result.ContainsKey(date))
                    result[date] = new Dictionary<string, Dictionary<int, int>>();

                List<string> meals = new();

                if (date == arrival)
                {
                    meals = GetMealsFromFirstMeal(order.FirstMealOnSite);
                }
                else if (date == departure)
                {
                    meals = GetMealsUpToLastMeal(order.LastMealOnSite);
                }
                else
                {
                    meals = new List<string> { "Frühstück", "Mittagessen", "Abendessen" };
                }

                foreach (var meal in meals)
                {
                    if (!result[date].ContainsKey(meal))
                        result[date][meal] = new Dictionary<int, int>();

                    if (!result[date][meal].ContainsKey(item))
                        result[date][meal][item] = 0;

                    result[date][meal][item]++;
                }
            }
        }

        return result.OrderBy(r => r.Key).ToDictionary();
    }

    private List<string> GetMealsFromFirstMeal(string? firstMeal)
    {
        return firstMeal?.ToLower() switch
        {
            "frühstück" => new List<string> { "Frühstück", "Mittagessen", "Abendessen" },
            "mittagessen" => new List<string> { "Mittagessen", "Abendessen" },
            "abendessen" => new List<string> { "Abendessen" },
            _ => new List<string> { "Unklar" }
        };
    }

    private List<string> GetMealsUpToLastMeal(string? lastMeal)
    {
        return lastMeal?.ToLower() switch
        {
            "frühstück" => new List<string> { "Frühstück" },    
            "mittagessen" => new List<string> { "Frühstück", "Mittagessen" },
            "abendessen" => new List<string> { "Frühstück", "Mittagessen", "Abendessen" },
            _ => new List<string> { "Unklar" }
        };
    }


    public async Task<List<PrismaOrder>> SearchGuestOrdersAsync(string searchTerm, int skip, int top)
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(r => ItemTypes.GAESTE.Contains(r.Item))
            .Where(o =>
                EF.Functions.Like(o.Code, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Email, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Name, $"%{searchTerm}%") ||
                EF.Functions.Like(o.MembershipNumber, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Group, $"%{searchTerm}%") ||
                EF.Functions.Like(o.GroupOther, $"%{searchTerm}%")
            )
            .OrderByDescending(o => o.OrderDate)
            .Skip(skip)
            .Take(Math.Abs(top - skip))
            .ToListAsync();
    }

    public async Task<int> CountGuestSearchOrdersAsync(string searchTerm)
    {
        return await _context.Orders
            .Where(o => o.Status != "c" && o.Status != "e")
            .Where(r => ItemTypes.GAESTE.Contains(r.Item))
            .Where(o =>
                EF.Functions.Like(o.Code, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Email, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Name, $"%{searchTerm}%") ||
                EF.Functions.Like(o.MembershipNumber, $"%{searchTerm}%") ||
                EF.Functions.Like(o.Group, $"%{searchTerm}%") ||
                EF.Functions.Like(o.GroupOther, $"%{searchTerm}%")
            )
            .CountAsync();
    }

    public async Task<List<PrismaOrder>> GetAllGuestOrdersAsync(int? skip = null, int? top = null)
    {
        if (skip == null || top == null)
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(r => ItemTypes.GAESTE.Contains(r.Item))
                .OrderByDescending(m => m.OrderDate)
                .ToListAsync();
        }
        else
        {
            return await _context.Orders
                .Where(o => o.Status != "c" && o.Status != "e")
                .Where(r => ItemTypes.GAESTE.Contains(r.Item))
                .OrderByDescending(m => m.OrderDate)
                .Skip(skip.Value)
                .Take(Math.Abs(top.Value - skip.Value))
                .ToListAsync();
        }
    }

    public async Task<int> CountAllGuestOrdersAsync()
    {
        return await _context.Orders
           .Where(o => o.Status != "c" && o.Status != "e")
           .Where(r => ItemTypes.GAESTE.Contains(r.Item))
           .CountAsync();
    }
}
