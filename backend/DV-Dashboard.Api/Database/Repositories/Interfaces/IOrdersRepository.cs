using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.DTOs.Stats;

namespace DvDashboard.Api.Database.Repositories.Interfaces;

public interface IOrdersRepository
{
    Task AddOrdersAsync(List<PrismaOrder> orders);
    Task<PrismaOrder> GetOrderByIdAsync(int id);
    Task<List<PrismaOrder>> GetAllOrdersAsync(int? skip = null, int? top = null);
    Task<List<PrismaOrder>> GetAllCheckedInOrdersAsync();
    Task<List<PrismaOrder>> GetAllForDVAsync(int dvId);
    Task<List<PrismaOrder>> GetOrdersByDayPresent(DateTime day);
    Task<List<PrismaOrder>> GetAllForMultipleDvsAsync(List<int> dvIds, List<int>? barIds = null, int? skip = null, int? top = null);
    Task<List<PrismaOrder>> GetAllForItemTypesAsync(List<int> itemIds);
    Task<int> CountAllAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<int> CountAllForMultipleDvsAsync(List<int> dvIds, List<int>? barIds, DateTime? startDate = null, DateTime? endDate = null);
    Task<List<PrismaOrder>> SearchOrdersAsync(List<int> dvIds, string searchTerm, List<int>? barIds = null, int skip = 0, int top = 0);
    Task<int> CountSearchOrdersAsync(List<int>? dvIds, string searchTerm, List<int>? barIds = null);
    Task<int> CountAllForDvsAndItemAsync(List<int>? dvIds, List<int>? barIds, List<int> itemIds);
    Task<int> CountAllCheckedInForDvsAndItemAsync(List<int>? dvIds, List<int>? barIds, List<int>? itemIds);
    Task<int> CountAllForItemsAsync(List<int> itemIds);
    Task<int> CountAllCheckedInForItemsAsync(List<int>? itemIds);
    Task<Dictionary<DateTime, int>> GetOrdersByDayAsync();
    Task<Dictionary<DateTime, int>> GetOrdersByDayForDvsAsync(List<int> dvIds, List<int>? barIds);
    Task<Dictionary<string, int>> GetAllAllergiesAsync(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false);
    Task<Dictionary<string, int>> GetAllFoodTypesAsync(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false);
    Task<Dictionary<string, int>> GetAllDietaryRules(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false);
    Task<Dictionary<string, int>> GetAllStaffAllergiesAsync();
    Task<Dictionary<string, int>> GetAllStaffFoodTypesAsync();
    Task<Dictionary<string, int>> GetAllStaffDietaryRules();
    Task<Dictionary<string, int>> GetAllByGroupsAsync(List<int>? dvIds = null, List<int>? barIds = null, bool includeProjektTeamAndHelpers = false);
    Task<Dictionary<string, int>> GetAllByDvsAsync();
    Task<Dictionary<DateOnly, Dictionary<int, int>>> GetNumForItemAndArrivalDate();
    Task<Dictionary<DateOnly, Dictionary<int, int>>> GetNumForItemAndDepartureDate();
    Task<Dictionary<DateOnly, Dictionary<int, int>>> GetNumForItemAndPresenceDates();
    Task<Dictionary<DateOnly, Dictionary<string, Dictionary<int, int>>>> GetNumForItemAndMealPresence(List<int>? excludedDvIds = null, List<int>? excludedBarIds = null);
    Task<Dictionary<string, CookingGroupStats>> GetAllByCookingGroupsAsync();
    int GetNumOfOrdersWithAllergies(List<int>? dvIds = null, List<int>? barIds = null);

    // Special Food
    Task<List<PrismaOrder>> GetOrdersWithSpecialFood(int? skip = null, int? top = null);
    Task<int> GetNumOrdersWithSpecialFood();

    // Skills
    Task<List<PrismaOrder>> GetOrdersWithSkills(int? skip = null, int? top = null);
    Task<int> GetNumOrdersWithSkills();

    // Gaeste
    Task<List<PrismaOrder>> SearchGuestOrdersAsync(string searchTerm, int skip = 0, int top = 0);
    Task<int> CountGuestSearchOrdersAsync(string searchTerm);
    Task<List<PrismaOrder>> GetAllGuestOrdersAsync(int? skip = null, int? top = null);
    Task<int> CountAllGuestOrdersAsync();
}
