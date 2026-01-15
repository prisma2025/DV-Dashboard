using ClosedXML.Excel;
using CsvHelper;
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Orders;
using DvDashboard.Api.DTOs.Orders.Extensions;
using DvDashboard.Api.DTOs.Pagination;
using DvDashboard.Api.Services.Interfaces;
using DvDashboard.Api.Utils;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("Orders/Skills")]
[Authorize]
[Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Inhalt)]
public class SkillsOrdersController : Controller
{
    private readonly IOrdersRepository ordersRepo;
    private readonly IUriService uriService;

    public SkillsOrdersController(IOrdersRepository ordersRepo, IUriService uriService)
    {
        this.ordersRepo = ordersRepo;
        this.uriService = uriService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SkilltimeOrderResponseDto>>> GetOrdersForSkilltime([FromQuery] PaginationFilter filter, [FromQuery] string? searchTerm = null)
    {
        List<PrismaOrder> orders = await ordersRepo.GetOrdersWithSkills(filter.Skip, filter.Top);
        int numOrders = await ordersRepo.GetNumOrdersWithSkills();

        var model = orders.ToSkilltimeOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("DownloadCsv")]
    public async Task<IActionResult> DownloadOrdersForSkilltimeAsCsv()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetOrdersWithSkills();
            IEnumerable<SkilltimeOrderCsvDto> model = orders.ToSkilltimeOrderCsvDtoList();

            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture))
            {
                csvWriter.Context.RegisterClassMap<SkilltimeOrderCsvDtoMap>();

                csvWriter.WriteHeader<SkilltimeOrderCsvDto>();
                csvWriter.NextRecord();
                csvWriter.WriteRecords(model);
            }

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-skills.csv";

            return File(memoryStream.ToArray(), "text/csv", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("DownloadExcel")]
    public async Task<IActionResult> DownloadOrdersForSkilltimeAsExcel()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetOrdersWithSkills();
            IEnumerable<SkilltimeOrderCsvDto> model = orders.ToSkilltimeOrderCsvDtoList();

            var mappings = SkilltimeOrderExcelDtoMap.GetMapping();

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

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-skills.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
