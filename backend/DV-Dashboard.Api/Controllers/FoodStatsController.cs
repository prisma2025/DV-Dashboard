using CsvHelper;
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Food;
using DvDashboard.Api.DTOs.Orders.Extensions;
using DvDashboard.Api.DTOs.Orders;
using DvDashboard.Api.Utils;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;
using DvDashboard.Api.DTOs.Pagination;
using DvDashboard.Api.Services.Interfaces;
using ClosedXML.Excel;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Verpflegung)]
public class FoodStatsController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IOrdersRepository ordersRepo;
    private readonly ICookingGroupRepository cookingGroupRepo;
    private readonly IUriService uriService;

    public FoodStatsController(UserManager<ApplicationUser> userManager, IOrdersRepository ordersRepo, ICookingGroupRepository cookingGroupRepo, IUriService uriService)
    {
        this.userManager = userManager;
        this.ordersRepo = ordersRepo;
        this.cookingGroupRepo = cookingGroupRepo;
        this.uriService = uriService;
    }

    [HttpGet]
    public async Task<ActionResult<List<FoodGroupStats>>> GetFoodStats()
    {
        List<FoodGroupStats> result = await GetFoodGroupStats();

        return result;
    }

    private async Task<List<FoodGroupStats>> GetFoodGroupStats()
    {
        List<FoodGroupStats> result = new List<FoodGroupStats>();

        var cookingGroups = cookingGroupRepo.GetAll();

        foreach (var cookingGroup in cookingGroups)
        {
            var dvIds = cookingGroup.Dioezesanverbands.Select(x => x.Id).ToList();
            var barIds = cookingGroup.BarIds;
            var includeTeam = cookingGroup.IncludeProjektTeamAndHelpers;

            result.Add(new FoodGroupStats()
            {
                GroupName = cookingGroup.Name,
                GroupId = cookingGroup.Id,
                GroupType = "CookingGroup",
                NumOfAllergies = await ordersRepo.GetAllAllergiesAsync(dvIds, barIds, includeTeam),
                NumOfDietaryRules = await ordersRepo.GetAllDietaryRules(dvIds, barIds, includeTeam),
                NumOfFoodType = await ordersRepo.GetAllFoodTypesAsync(dvIds, barIds, includeTeam),
            });
        }

        var sortedResult = result.OrderBy(r => r.GroupName).ToList();

        return sortedResult;
    }

    [HttpGet("DownloadCsvForOrgaTool")]
    public async Task<IActionResult> DownloadFoodOrdersAsCsvForOrgaTool()
    {
        try
        {
            var cookingGroups = cookingGroupRepo.GetAll();

            var orders = await ordersRepo.GetAllOrdersAsync();
            IEnumerable<OrgaToolCsvOrderDto> model = orders.ToOrgaToolCsvOrderDtoList(cookingGroups);

            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture))
            {
                csvWriter.Context.RegisterClassMap<OrgaToolCsvOrderDtoMap>();

                csvWriter.WriteHeader<OrgaToolCsvOrderDto>();
                csvWriter.NextRecord();
                csvWriter.WriteRecords(model);
            }

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-verpflegung.csv";

            return File(memoryStream.ToArray(), "text/csv", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("OrdersWithSpecialFood")]
    public async Task<ActionResult<PaginationResponse<PrismaOrder>>> GetOrdersWithSpecialFood([FromQuery] PaginationFilter filter)
    {
        var orders = await ordersRepo.GetOrdersWithSpecialFood(filter.Skip, filter.Top);
        var numOrders = await ordersRepo.GetNumOrdersWithSpecialFood();

        var model = orders.ToOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("ConstructionPhase")]
    public async Task<ActionResult<List<ConstructionPhaseFoodStats>>> GetConstructionPhaseFoodStats()
    {
        var result = new List<ConstructionPhaseFoodStats>();

        for (DateTime date = new DateTime(2025,4,25); date <= new DateTime(2025, 4, 29); date = date.AddDays(1))
        {
            result.Add(await GetResultsForDate(date));
        }

        for (DateTime date = new DateTime(2025, 5, 5); date <= new DateTime(2025, 5, 7); date = date.AddDays(1))
        {
            result.Add(await GetResultsForDate(date));
        }

        var sortedResult = result.OrderBy(r => r.Day);

        return Ok(sortedResult);
    }

    private async Task<ConstructionPhaseFoodStats> GetResultsForDate(DateTime date)
    {
        var orders = await ordersRepo.GetOrdersByDayPresent(date);

        var ordersOmnivore = orders.Where(o => o.FoodType == "Omnivor (Alles)" || o.FoodType == "Omnivore (Everything)").ToList();
        var ordersVegetarian = orders.Where(o => o.FoodType == "Vegetarisch" || o.FoodType == "Vegetarian").ToList();
        var ordersVegan = orders.Where(o => o.FoodType == "Vegan").ToList();

        var dateResult = new ConstructionPhaseFoodStats()
        {
            Day = date,
            NumOmnivore = ordersOmnivore.Count(),
            NumVegetarian = ordersVegetarian.Count(),
            NumVegan = ordersVegan.Count(),
            AllergiesOmnivore = GetAllergySummary(ordersOmnivore),
            AllergiesVegetarian = GetAllergySummary(ordersVegetarian),
            AllergiesVegan = GetAllergySummary(ordersVegan)
        };
        return dateResult;
    }

    private string GetAllergySummary(List<PrismaOrder> orders)
    {
        var allItems = orders
            .Select(o => o.DietaryRule)
            .Where(d => !string.IsNullOrEmpty(d) && d != "nein")
            .Concat(orders.SelectMany(o => o.Allergies))
            .Concat(orders.Select(o => o.AllergiesOthers).Where(a => !string.IsNullOrEmpty(a)))
            .GroupBy(a => a)
            .Select(g => $"{g.Count()}x {g.Key}")
            .OrderByDescending(s => s);

        return string.Join(", ", allItems);
    }

    [HttpGet("OrdersWithSpecialFood/DownloadCsv")]
    public async Task<IActionResult> DownloadSpecialFoodOrdersAsCsv()
    {
        try
        {
            var orders = await ordersRepo.GetOrdersWithSpecialFood();
            IEnumerable<SpecialFoodOrderCsvDto> model = orders.ToSpecialFoodOrderCsvDtoList();

            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture))
            {
                csvWriter.Context.RegisterClassMap<SpecialFoodOrderCsvDtoMap>();

                csvWriter.WriteHeader<SpecialFoodOrderCsvDto>();
                csvWriter.NextRecord();
                csvWriter.WriteRecords(model);
            }

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-verpflegung.csv";

            return File(memoryStream.ToArray(), "text/csv", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("OrdersWithSpecialFood/DownloadExcel")]
    public async Task<IActionResult> DownloadAsExcel()
    {
        try
        {
            var orders = await ordersRepo.GetOrdersWithSpecialFood();
            IEnumerable<SpecialFoodOrderCsvDto> model = orders.ToSpecialFoodOrderCsvDtoList();
            var mappings = SpecialFoodOrderExcelDtoMap.GetMapping();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Orders");

            int col = 1;
            foreach (var header in mappings.Keys)
            {
                worksheet.Cell(1, col).Value = header;
                col++;
            }

            int row = 2;
            foreach (var item in model)
            {
                col = 1;
                foreach (var map in mappings.Values)
                {
                    worksheet.Cell(row, col).Value = map(item);
                    col++;
                }
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var memoryStream = new MemoryStream();
            workbook.SaveAs(memoryStream);

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-verpflegung.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
