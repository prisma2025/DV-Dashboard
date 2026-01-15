using ClosedXML.Excel;
using CsvHelper;
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Orders;
using DvDashboard.Api.DTOs.Orders.Extensions;
using DvDashboard.Api.DTOs.Pagination;
using DvDashboard.Api.Services.Interfaces;
using DvDashboard.Api.Utils;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("Orders/Staff")]
[Authorize]
[Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Staff)]
public class StaffOrdersController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IStaffOrdersRepository ordersRepo;
    private readonly IDioezesanverbandRepository dvRepo;
    private readonly IUriService uriService;
    private readonly ICookingGroupRepository cookingGroupRepo;

    public StaffOrdersController(UserManager<ApplicationUser> userManager, IStaffOrdersRepository ordersRepo, IDioezesanverbandRepository dvRepo, IUriService uriService, ICookingGroupRepository cookingGroupRepo)
    {
        this.userManager = userManager;
        this.ordersRepo = ordersRepo;
        this.dvRepo = dvRepo;
        this.uriService = uriService;
        this.cookingGroupRepo = cookingGroupRepo;
    }

    [HttpGet("Project")]
    public async Task<ActionResult<IEnumerable<StaffOrderResponseDto>>> GetProjectStaffAsync([FromQuery] PaginationFilter filter, [FromQuery] string? searchTerm = null)
    {
        List<PrismaOrder> orders;
        int numOrders;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            orders = await ordersRepo.SearchProjectStaffOrdersAsync(searchTerm, filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountProjectStaffSearchOrdersAsync(searchTerm);
        }
        else
        {
            orders = await ordersRepo.GetAllProjectStaffOrdersAsync(filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountAllProjectStaffOrdersAsync();  
        }

        var model = orders.ToStaffOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("Team")]
    public async Task<ActionResult<IEnumerable<StaffOrderResponseDto>>> GetTeamAsync([FromQuery] PaginationFilter filter, [FromQuery] string? searchTerm = null)
    {
        List<PrismaOrder> orders;
        int numOrders;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            orders = await ordersRepo.SearchTeamOrdersAsync(searchTerm, filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountTeamSearchOrdersAsync(searchTerm);
        }
        else
        {
            orders = await ordersRepo.GetAllTeamOrdersAsync(filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountAllTeamOrdersAsync();
        }

        var model = orders.ToStaffOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("Bar")]
    public async Task<ActionResult<IEnumerable<StaffOrderResponseDto>>> GetBarStaffAsync([FromQuery] PaginationFilter filter, [FromQuery] string? searchTerm = null)
    {
        List<PrismaOrder> orders;
        int numOrders;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            orders = await ordersRepo.SearchBarStaffOrdersAsync(searchTerm, filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountBarStaffSearchOrdersAsync(searchTerm);
        }
        else
        {
            orders = await ordersRepo.GetAllBarStaffOrdersAsync(filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountAllBarStaffOrdersAsync();
        }

        var model = orders.ToStaffOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("ConstructionDismantling")]
    public async Task<ActionResult<IEnumerable<StaffOrderResponseDto>>> GetConstructionDismantlingStaffAsync([FromQuery] PaginationFilter filter, [FromQuery] string? searchTerm = null)
    {
        List<PrismaOrder> orders;
        int numOrders;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            orders = await ordersRepo.SearchConstructionDismantlingStaffOrdersAsync(searchTerm, filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountConstructionDismantlingStaffSearchOrdersAsync(searchTerm);
        }
        else
        {
            orders = await ordersRepo.GetAllConstructionDismantlingStaffOrdersAsync(filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountAllConstructionDismantlingStaffOrdersAsync();
        }

        var model = orders.ToStaffOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("BarStats")]
    public async Task<ActionResult<Dictionary<string, int>>> GetOrdersByBarNames()
    {
        var orders = await ordersRepo.GetNumOfOrdersByBar();
        return Ok(orders);
    }

    [HttpGet("Project/DownloadCsv")]
    public async Task<IActionResult> DownloadProjectStaffAsCsv()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllProjectStaffOrdersAsync();
            IEnumerable<StaffOrderCsvDto> model = orders.ToStaffOrderCsvDtoList();

            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture))
            {
                csvWriter.Context.RegisterClassMap<StaffOrderCsvDtoMap>();

                csvWriter.WriteHeader<StaffOrderCsvDto>();
                csvWriter.NextRecord();
                csvWriter.WriteRecords(model);
            }

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-projekthelfende.csv";

            return File(memoryStream.ToArray(), "text/csv", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("Project/DownloadExcel")]
    public async Task<IActionResult> DownloadProjectStaffOrdersAsExcel()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllProjectStaffOrdersAsync();
            IEnumerable<StaffOrderCsvDto> model = orders.ToStaffOrderCsvDtoList();

            var mappings = StaffOrderExcelDtoMap.GetMapping();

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

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-projekthelfende.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("Team/DownloadCsv")]
    public async Task<IActionResult> DownloadTeamAsCsv()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllTeamOrdersAsync();
            IEnumerable<StaffOrderCsvDto> model = orders.ToStaffOrderCsvDtoList();

            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture))
            {
                csvWriter.Context.RegisterClassMap<StaffOrderCsvDtoMap>();

                csvWriter.WriteHeader<StaffOrderCsvDto>();
                csvWriter.NextRecord();
                csvWriter.WriteRecords(model);
            }

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-team.csv";

            return File(memoryStream.ToArray(), "text/csv", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("Team/DownloadExcel")]
    public async Task<IActionResult> DownloadTeamOrdersAsExcel()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllTeamOrdersAsync();
            IEnumerable<StaffOrderCsvDto> model = orders.ToStaffOrderCsvDtoList();

            var mappings = StaffOrderExcelDtoMap.GetMapping();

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

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-team.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("Bar/DownloadCsv")]
    public async Task<IActionResult> DownloadBarStaffAsCsv()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllBarStaffOrdersAsync();
            IEnumerable<StaffOrderCsvDto> model = orders.ToStaffOrderCsvDtoList();

            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture))
            {
                csvWriter.Context.RegisterClassMap<StaffOrderCsvDtoMap>();

                csvWriter.WriteHeader<StaffOrderCsvDto>();
                csvWriter.NextRecord();
                csvWriter.WriteRecords(model);
            }

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-barhelfende.csv";

            return File(memoryStream.ToArray(), "text/csv", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("Bar/DownloadExcel")]
    public async Task<IActionResult> DownloadBarStaffOrdersAsExcel()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllBarStaffOrdersAsync();
            IEnumerable<BarStaffOrderCsvDto> model = orders.ToBarStaffOrderCsvDtoList();

            var mappings = BarStaffOrderExcelDtoMap.GetMapping();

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

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-barhelfende.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("ConstructionDismantling/DownloadExcel")]
    public async Task<IActionResult> DownloadConstructionDismantlingStaffOrdersAsExcel()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllConstructionDismantlingStaffOrdersAsync();
            IEnumerable<StaffOrderCsvDto> model = orders.ToStaffOrderCsvDtoList();

            var mappings = StaffOrderExcelDtoMap.GetMapping();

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

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-auf_abbauhelfende.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
