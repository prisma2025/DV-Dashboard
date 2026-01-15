using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.MerchOrders;
using DvDashboard.Api.Services.Interfaces;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class MerchOrdersController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IMerchOrdersRepository merchOrdersRepo;
    private readonly IUriService uriService;
    private readonly IMerchWaitinglistEntriesRepository merchWaitinglistEntriesRepo;

    public MerchOrdersController(UserManager<ApplicationUser> userManager, IMerchOrdersRepository merchOrdersRepo, IUriService uriService, IMerchWaitinglistEntriesRepository merchWaitinglistEntriesRepo)
    {
        this.userManager = userManager;
        this.merchOrdersRepo = merchOrdersRepo;
        this.uriService = uriService;
        this.merchWaitinglistEntriesRepo = merchWaitinglistEntriesRepo;
    }

    [HttpGet("Overview")]
    [Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt)]
    public async Task<ActionResult<MerchOrdersOverviewDto>> GetMerchOrdersOverview()
    {
        var merchOders = await merchOrdersRepo.GetMerchOrderOverviewAsync();
        return Ok(merchOders);
    }

    [HttpGet("HalstuchWaitinglist")]
    [Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt)]
    public async Task<ActionResult<int>> GetNumOfWaitinglistEntriesForHalstuch()
    {
        var merchOrders = await merchWaitinglistEntriesRepo.GetNumOfWaitinglistEntriesForItem(38);

        return Ok(merchOrders);
    }
}