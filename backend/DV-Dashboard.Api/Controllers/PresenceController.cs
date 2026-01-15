using ClosedXML.Excel;
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Orders.Extensions;
using DvDashboard.Api.DTOs.Orders;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Verpflegung)]
public class PresenceController : Controller
{
    private readonly IOrdersRepository ordersRepo;

    public PresenceController(IOrdersRepository ordersRepo)
    {
        this.ordersRepo = ordersRepo;
    }

    [HttpGet("OrdersByArrival")]
    public async Task<ActionResult<Dictionary<DateOnly, Dictionary<int, int>>>> GetAllOrdersByArrivalDate()
    {
        var result = await ordersRepo.GetNumForItemAndArrivalDate();
        return Ok(result);
    }

    [HttpGet("OrdersByDeparture")]
    public async Task<ActionResult<Dictionary<DateOnly, Dictionary<int, int>>>> GetAllOrdersByDepartureDate()
    {
        var result = await ordersRepo.GetNumForItemAndDepartureDate();
        return Ok(result);
    }

    [HttpGet("OrdersByPresence")]
    public async Task<ActionResult<Dictionary<DateOnly, Dictionary<int, int>>>> GetAllOrdersByPresenceDates()
    {
        var result = await ordersRepo.GetNumForItemAndPresenceDates();
        return Ok(result);
    }

    [HttpGet("StaffOrdersByMealPresence")]
    public async Task<ActionResult<Dictionary<DateOnly, Dictionary<string, Dictionary<int, int>>>>> GetAllStaffOrdersByMeal()
    {
        var result = await ordersRepo.GetNumForItemAndMealPresence([89, 90], [43]);
        return Ok(result);
    }

    [HttpGet("StaffOrdersByMealPresence/DownloadExcel")]
    public async Task<IActionResult> DownloadStaffOrdersByMealPresenceAsExcel()
    {
        try
        {
            var mealPresenceStats = await ordersRepo.GetNumForItemAndMealPresence([89, 90], [43]);
            var mealOrder = new List<string> { "Frühstück", "Mittagessen", "Abendessen", "Unklar" };

            List<StaffFoodExcelDto> model = new List<StaffFoodExcelDto>();
            var dateRowTracker = new Dictionary<string, List<int>>();
            int currentRow = 2;

            foreach (var dayStat in mealPresenceStats)
            {
                var sortedDayStats = dayStat.Value.OrderBy(stat => mealOrder.IndexOf(stat.Key)).ToList();

                foreach (var stat in sortedDayStats)
                {
                    stat.Value.TryGetValue(23, out var dv);
                    stat.Value.TryGetValue(5, out var project);
                    stat.Value.TryGetValue(20, out var bar);
                    stat.Value.TryGetValue(45, out var team);
                    stat.Value.TryGetValue(46, out var construction);
                    stat.Value.TryGetValue(21, out var guests);

                    string formattedDate = dayStat.Key == DateOnly.MinValue
                        ? "Nicht angegeben"
                        : dayStat.Key.ToString("ddd dd.MM.yyyy", new CultureInfo("de-DE"));

                    var modelRow = new StaffFoodExcelDto()
                    {
                        Date = formattedDate,
                        Meal = stat.Key,
                        DvHelpers = dv != 0 || stat.Value.ContainsKey(23) ? dv.ToString() : "",
                        ProjectHelpers = project != 0 || stat.Value.ContainsKey(5) ? project.ToString() : "",
                        BarHelpers = bar != 0 || stat.Value.ContainsKey(20) ? bar.ToString() : "",
                        Team = team != 0 || stat.Value.ContainsKey(45) ? team.ToString() : "",
                        ConstructionDismantlingHelpers = construction != 0 || stat.Value.ContainsKey(46) ? construction.ToString() : "",
                        Guests = guests != 0 || stat.Value.ContainsKey(21) ? guests.ToString() : "",
                    };

                    model.Add(modelRow);

                    if (!dateRowTracker.ContainsKey(formattedDate))
                        dateRowTracker[formattedDate] = new List<int>();
                    dateRowTracker[formattedDate].Add(currentRow);

                    currentRow++;
                }
            }

            var mappings = StaffFoodExcelDtoMap.GetMapping();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Anwesenheit Mahlzeiten");

            int col = 1;
            foreach (var header in mappings.Keys)
            {
                worksheet.Cell(1, col).Value = header;
                worksheet.Cell(1, col).Style.Font.Bold = true;
                worksheet.Cell(1, col).Style.Fill.BackgroundColor = XLColor.LightGray;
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

            foreach (var kvp in dateRowTracker)
            {
                var rows = kvp.Value;
                int firstRow = rows.First();
                int lastRow = rows.Last();

                if (rows.Count > 1)
                {
                    worksheet.Range($"A{firstRow}:A{lastRow}").Merge();
                    worksheet.Range($"A{firstRow}:A{lastRow}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range($"A{firstRow}:A{lastRow}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                }

                worksheet.Range($"A{lastRow}:H{lastRow}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                worksheet.Range($"A{lastRow}:H{lastRow}").Style.Border.BottomBorderColor = XLColor.Black;
            }

            worksheet.Columns().AdjustToContents();

            using var memoryStream = new MemoryStream();
            workbook.SaveAs(memoryStream);

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anwesenheit-mahlzeiten.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
