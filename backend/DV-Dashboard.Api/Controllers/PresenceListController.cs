using ClosedXML.Excel;
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.DTOs.Orders.Extensions;
using DvDashboard.Api.DTOs.Orders;
using DvDashboard.Api.Utils;
using Microsoft.AspNetCore.Mvc;
using DvDashboard.Api.Database.Repositories.Interfaces;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[ApiKeyAuth]
public class PresenceListController : Controller
{
    private readonly IOrdersRepository ordersRepo;
    private readonly ICookingGroupRepository cookingGroupRepo;

    public PresenceListController(IOrdersRepository ordersRepo, ICookingGroupRepository cookingGroupRepo)
    {
        this.ordersRepo = ordersRepo;
        this.cookingGroupRepo = cookingGroupRepo;
    }

    [HttpGet]
    public async Task<IActionResult> DownloadAsExcel()
    {
        try
        {
            var mappings = EmergencyListDtoMap.GetMapping();
            using var workbook = new XLWorkbook();

            List<PrismaOrder> orders = await ordersRepo.GetAllCheckedInOrdersAsync();
            var cookingGroups = cookingGroupRepo.GetAll();

            var bars = orders.Where(m => m.Item == 20).ToList();
            List<EmergencyListDto> barsModel = bars.ToEmergencyListDtoList(cookingGroups).ToList();

            var projekthelfende = orders.Where(m => m.Item == 5 || m.Item == 45).ToList();
            List<EmergencyListDto> projektModel = projekthelfende.ToEmergencyListDtoList(cookingGroups).ToList();

            var rest = orders.Except(bars).Except(projekthelfende).ToList();
            List<EmergencyListDto> restModel = rest.ToEmergencyListDtoList(cookingGroups).ToList();

            if (bars.Any()) AddWorksheet(workbook, "Bars", barsModel, mappings);
            if (projekthelfende.Any()) AddWorksheet(workbook, "Projekthelfende", projektModel, mappings);

            var grouped = restModel.GroupBy(m => m.Dioezesanverband);
            if(grouped.Count() == 0)
            {
                AddWorksheet(workbook, "Sonstige", new List<EmergencyListDto>(), mappings);
            }

            foreach (var dv in grouped)
            {
                var dvName = GetDvName(dv.Key);
                AddWorksheet(workbook, dvName, dv.ToList(), mappings);
            }

            using var memoryStream = new MemoryStream();
            workbook.SaveAs(memoryStream);

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anwesend.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    private void AddWorksheet(XLWorkbook workbook, string name, List<EmergencyListDto> data, Dictionary<string, Func<EmergencyListDto, string>> mappings)
    {
        var worksheet = workbook.Worksheets.Add(name);
        int col = 1;

        foreach (var header in mappings.Keys)
        {
            worksheet.Cell(1, col).Value = header;
            col++;
        }

        var sortedData = data.OrderBy(d => d.Name);

        int row = 2;
        foreach (var item in sortedData)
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

        var pageSetup = worksheet.PageSetup;
        pageSetup.PageOrientation = XLPageOrientation.Landscape;
        pageSetup.PaperSize = XLPaperSize.A4Paper;
        pageSetup.FitToPages(1, 0); // 1 page wide, unlimited pages tall

        worksheet.PageSetup.Margins.Top = 0.5;
        worksheet.PageSetup.Margins.Bottom = 0.5;
        worksheet.PageSetup.Margins.Left = 0.5;
        worksheet.PageSetup.Margins.Right = 0.5;
    }

    private static string GetDvName(string input)
    {
        if (input.Contains("Bundesverband"))
        {
            return "Bundesverband";
        }

        var marker = "Diözesanverband ";
        var index = input.IndexOf(marker);
        if (index >= 0)
        {
            return input.Substring(index + marker.Length).Trim();
        }

        return "Sonstige";
    }

}
