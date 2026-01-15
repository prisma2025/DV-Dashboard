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
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class OrdersController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IOrdersRepository ordersRepo;
    private readonly IDioezesanverbandRepository dvRepo;
    private readonly IUriService uriService;
    private readonly ICookingGroupRepository cookingGroupRepo;

    public OrdersController(UserManager<ApplicationUser> userManager, IOrdersRepository ordersRepo, IDioezesanverbandRepository dvRepo, IUriService uriService, ICookingGroupRepository cookingGroupRepo)
    {
        this.userManager = userManager;
        this.ordersRepo = ordersRepo;
        this.dvRepo = dvRepo;
        this.uriService = uriService;
        this.cookingGroupRepo = cookingGroupRepo;
    }

    [HttpGet]
    [Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Dioezesanverantwortliche)]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetAllAsync([FromQuery] PaginationFilter filter, [FromQuery] string? searchTerm = null, [FromQuery] Guid? cookingGroupId = null)
    {
        Guid? userId = (await userManager.GetUserAsync(HttpContext.User)).Id;
        var user = await userManager.Users
            .Include(u => u.CookingGroup)
            .ThenInclude(cg => cg.Dioezesanverbands)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return Unauthorized();
        }

        List<PrismaOrder> orders;
        int numOrders;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            if (User.IsInRole(UserRoles.Dioezesanverantwortliche))
            {
                if (user.CookingGroup == null)
                {
                    return Ok(new List<PrismaOrder>());
                }

                List<int> dvIds = user.CookingGroup.Dioezesanverbands.Select(dv => dv.Id).ToList();
                List<int>? barIds = user.CookingGroup.BarIds;
                orders = await ordersRepo.SearchOrdersAsync(dvIds, searchTerm, barIds, filter.Skip, filter.Top);
                numOrders = await ordersRepo.CountSearchOrdersAsync(dvIds, searchTerm, barIds);
            }
            else
            {
                if(cookingGroupId == null || cookingGroupId == Guid.Empty)
                {
                    orders = await ordersRepo.SearchOrdersAsync(null, searchTerm, null, filter.Skip, filter.Top);
                    numOrders = await ordersRepo.CountSearchOrdersAsync(null, searchTerm);
                }
                else
                {
                    var cookingGroup = cookingGroupRepo.GetById(cookingGroupId.Value);

                    if(cookingGroup == null)
                    {
                        return BadRequest();
                    }

                    List<int> dvIds = cookingGroup.Dioezesanverbands.Select(dv => dv.Id).ToList();
                    List<int>? barIds = cookingGroup.BarIds;
                    orders = await ordersRepo.SearchOrdersAsync(dvIds, searchTerm, barIds, filter.Skip, filter.Top);
                    numOrders = await ordersRepo.CountSearchOrdersAsync(dvIds, searchTerm, barIds);
                }
            }
        }
        else
        {
            if (User.IsInRole(UserRoles.Dioezesanverantwortliche))
            {
                if (user.CookingGroup == null)
                {
                    return Ok(new List<PrismaOrder>());
                }

                List<int> dvIds = user.CookingGroup.Dioezesanverbands.Select(dv => dv.Id).ToList();
                List<int>? barIds = user.CookingGroup.BarIds;
                orders = await ordersRepo.GetAllForMultipleDvsAsync(dvIds, barIds, filter.Skip, filter.Top);
                numOrders = await ordersRepo.CountAllForMultipleDvsAsync(dvIds, barIds);
            }
            else
            {
                if (cookingGroupId == null || cookingGroupId == Guid.Empty)
                {
                    orders = await ordersRepo.GetAllOrdersAsync(filter.Skip, filter.Top);
                    numOrders = await ordersRepo.CountAllAsync();
                }
                else
                {
                    var cookingGroup = cookingGroupRepo.GetById(cookingGroupId.Value);

                    if (cookingGroup == null)
                    {
                        return BadRequest();
                    }

                    List<int> dvIds = cookingGroup.Dioezesanverbands.Select(dv => dv.Id).ToList();
                    List<int>? barIds = cookingGroup.BarIds;
                    orders = await ordersRepo.GetAllForMultipleDvsAsync(dvIds, barIds, filter.Skip, filter.Top);
                    numOrders = await ordersRepo.CountAllForMultipleDvsAsync(dvIds, barIds);
                }
            }
        }

        var model = orders.ToOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("Guests")]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetGuestsAsync([FromQuery] PaginationFilter filter, [FromQuery] string? searchTerm = null)
    {
        List<PrismaOrder> orders;
        int numOrders;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            orders = await ordersRepo.SearchGuestOrdersAsync(searchTerm, filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountGuestSearchOrdersAsync(searchTerm);
        }
        else
        {
            orders = await ordersRepo.GetAllGuestOrdersAsync(filter.Skip, filter.Top);
            numOrders = await ordersRepo.CountAllGuestOrdersAsync();
        }

        var model = orders.ToOrderResponseDtoList();

        var pagedResponse = PaginatedResponseHelper.CreatePagedResponse(model, filter, numOrders, uriService, Request.Path.Value!);
        return Ok(pagedResponse);
    }

    [HttpGet("Guests/DownloadExcel")]
    public async Task<IActionResult> DownloadBarStaffOrdersAsExcel()
    {
        try
        {
            List<PrismaOrder> orders = await ordersRepo.GetAllGuestOrdersAsync();
            IEnumerable<GuestOrderCsvDto> model = orders.ToGuestOrderCsvDtoList();

            var mappings = GuestOrderExcelDtoMap.GetMapping();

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

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen-gaeste.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }


    [HttpGet("DownloadCsv")]
    [Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Dioezesanverantwortliche)]
    public async Task<IActionResult> DownloadAsCsv()
    {
        try
        {
            Guid? userId = (await userManager.GetUserAsync(HttpContext.User)).Id;
            var user = await userManager.Users
                .Include(u => u.CookingGroup)
                .ThenInclude(cg => cg.Dioezesanverbands)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return Unauthorized();
            }

            List<PrismaOrder> orders;

            if (User.IsInRole(UserRoles.Dioezesanverantwortliche))
            {
                if (user.CookingGroup == null)
                {
                    return Ok(new List<PrismaOrder>());
                }

                List<int> dvIds = user.CookingGroup.Dioezesanverbands.Select(dv => dv.Id).ToList();
                List<int>? barIds = user.CookingGroup.BarIds;
                orders = await ordersRepo.GetAllForMultipleDvsAsync(dvIds, barIds);
            }
            else
            {
                orders = await ordersRepo.GetAllOrdersAsync();
            }

            var cookingGroups = cookingGroupRepo.GetAll();
            IEnumerable<OrderCsvDto> model = orders.ToOrderCsvDtoList(cookingGroups);

            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
            using (var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture))
            {
                csvWriter.Context.RegisterClassMap<OrderCsvDtoMap>();

                csvWriter.WriteHeader<OrderCsvDto>();
                csvWriter.NextRecord();
                csvWriter.WriteRecords(model);
            }

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen.csv";

            return File(memoryStream.ToArray(), "text/csv", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("DownloadExcel")]
    [Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Dioezesanverantwortliche)]
    public async Task<IActionResult> DownloadAsExcel()
    {
        try
        {
            Guid? userId = (await userManager.GetUserAsync(HttpContext.User)).Id;
            var user = await userManager.Users
                .Include(u => u.CookingGroup)
                .ThenInclude(cg => cg.Dioezesanverbands)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return Unauthorized();
            }

            List<PrismaOrder> orders;

            if (User.IsInRole(UserRoles.Dioezesanverantwortliche))
            {
                if (user.CookingGroup == null)
                {
                    return Ok(new List<PrismaOrder>());
                }

                List<int> dvIds = user.CookingGroup.Dioezesanverbands.Select(dv => dv.Id).ToList();
                List<int>? barIds = user.CookingGroup.BarIds;
                orders = await ordersRepo.GetAllForMultipleDvsAsync(dvIds, barIds);
            }
            else
            {
                orders = await ordersRepo.GetAllOrdersAsync();
            }

            var cookingGroups = cookingGroupRepo.GetAll();
            IEnumerable<OrderCsvDto> model = orders.ToOrderCsvDtoList(cookingGroups);

            var mappings = OrderExcelDtoMap.GetMapping();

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

            var filename = DateTime.Now.ToString("yyyyMMddHHmm") + "_prisma-anmeldungen.xlsx";

            return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}
