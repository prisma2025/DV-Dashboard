using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Stats;
using DvDashboard.Api.Utils;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Verpflegung + ", " + UserRoles.Dioezesanverantwortliche + ", " 
    + UserRoles.Staff + ", " + UserRoles.Inhalt)]
public class StatsController : Controller
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IOrdersRepository ordersRepo;
    private readonly ICookingGroupRepository cookingGroupRepo;

    public StatsController(UserManager<ApplicationUser> userManager, IOrdersRepository ordersRepo, ICookingGroupRepository cookingGroupRepo)
    {
        this.userManager = userManager;
        this.ordersRepo = ordersRepo;
        this.cookingGroupRepo = cookingGroupRepo;
    }

    [HttpGet("Orders")]
    public async Task<ActionResult<OrderStatsReturnDto>> GetOrderStats([FromQuery] Guid? cookingGroupId)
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

        if (User.IsInRole(UserRoles.Dioezesanverantwortliche))
        {
            if (user.CookingGroup == null)
            {
                return Ok();
            }
            OrderStatsReturnDto result = await GetOrderStatsForCookingGroupAsync(user.CookingGroup);

            return Ok(result);
        }
        else
        {
            if(cookingGroupId == null || cookingGroupId == Guid.Empty)
            {
                OrderStatsReturnDto res = await GetStatsForAllAsync();
                return Ok(res);
            }
            else
            {
                var cookingGroup = cookingGroupRepo.GetById(cookingGroupId.Value);
                if(cookingGroup == null)
                {
                    return BadRequest();
                }

                OrderStatsReturnDto res = await GetOrderStatsForCookingGroupAsync(cookingGroup);
                return Ok(res);
            }

        }
    }

    [HttpGet("CookingGroups")]
    public async Task<ActionResult<Dictionary<string, CookingGroupStats>>> GetOrdersByBarNames()
    {
        var orders = await ordersRepo.GetAllByCookingGroupsAsync();
        return Ok(orders);
    }

    private async Task<OrderStatsReturnDto> GetStatsForAllAsync()
    {
        return new OrderStatsReturnDto()
        {
            GroupName = "Gesamtübersicht",
            OrdersTotal = await ordersRepo.CountAllAsync(),
            OrdersTotalCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(null),
            OrdersParticipants = await ordersRepo.CountAllForItemsAsync(ItemTypes.TEILNEHMENDE_GESAMT),
            OrdersParticipantsCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(ItemTypes.TEILNEHMENDE_GESAMT),
            OrdersHelpers = await ordersRepo.CountAllForItemsAsync(ItemTypes.HELFENDE),
            OrdersHelpersCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(ItemTypes.HELFENDE),
            OrdersChildren = await ordersRepo.CountAllForItemsAsync(ItemTypes.KINDER),
            OrdersChildrenCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(ItemTypes.KINDER),
            OrdersLastTwoWeeks = await ordersRepo.CountAllAsync(DateTime.Now.AddDays(-14), DateTime.Now),
            OrdersByDay = await ordersRepo.GetOrdersByDayAsync(),
            NumOfAllergies = await ordersRepo.GetAllAllergiesAsync(),
            NumOfFoodType = await ordersRepo.GetAllFoodTypesAsync(),
            NumOfGroups = await ordersRepo.GetAllByDvsAsync(),
            NumOfDietaryRules = await ordersRepo.GetAllDietaryRules(),
            AllergiesAndDietaryRulesTotal = ordersRepo.GetNumOfOrdersWithAllergies(),
            HelpersBar = await ordersRepo.CountAllForItemsAsync(new List<int>() { ItemTypes.BARHELFER }),
            HelpersBarCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(new List<int>() { ItemTypes.BARHELFER }),
            HelpersDv = await ordersRepo.CountAllForItemsAsync(new List<int>() { ItemTypes.DIOEZESANHELFER }),
            HelpersDvCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(new List<int>() { ItemTypes.DIOEZESANHELFER }),
            HelpersProject = await ordersRepo.CountAllForItemsAsync(new List<int>() { ItemTypes.PROJEKTHELFER }),
            HelpersProjectCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(new List<int>() { ItemTypes.PROJEKTHELFER }),
            HelpersTeam = await ordersRepo.CountAllForItemsAsync(new List<int>() { ItemTypes.PROJEKTTEAM }),
            HelpersTeamCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(new List<int>() { ItemTypes.PROJEKTTEAM }),
            HelpersConstructionDismantling = await ordersRepo.CountAllForItemsAsync(new List<int>() { ItemTypes.AUF_ABBAUHELFER }),
            HelpersConstructionDismantlingCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(new List<int>() { ItemTypes.AUF_ABBAUHELFER }),
            Guests = await ordersRepo.CountAllForItemsAsync(ItemTypes.GAESTE),
            GuestsCheckedIn = await ordersRepo.CountAllCheckedInForItemsAsync(ItemTypes.GAESTE),
        };
    }

    private async Task<OrderStatsReturnDto> GetOrderStatsForCookingGroupAsync(CookingGroup cookingGroup)
    {
        List<int> dvIds = cookingGroup.Dioezesanverbands.Select(dv => dv.Id).ToList();
        List<int>? barIds = cookingGroup.BarIds;

        var result = new OrderStatsReturnDto()
        {
            GroupName = cookingGroup.Name,
            OrdersTotal = await ordersRepo.CountAllForMultipleDvsAsync(dvIds, barIds),
            OrdersTotalCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, barIds, null),
            OrdersParticipants = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, ItemTypes.TEILNEHMENDE_GESAMT),
            OrdersParticipantsCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, ItemTypes.TEILNEHMENDE_GESAMT),
            OrdersHelpers = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.DIOEZESANHELFER }),
            OrdersHelpersCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.DIOEZESANHELFER }),
            OrdersChildren = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, ItemTypes.KINDER),
            OrdersChildrenCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, ItemTypes.KINDER ),
            OrdersLastTwoWeeks = await ordersRepo.CountAllForMultipleDvsAsync(dvIds, barIds, DateTime.Now.AddDays(-14), DateTime.Now),
            OrdersByDay = await ordersRepo.GetOrdersByDayForDvsAsync(dvIds, barIds),
            NumOfAllergies = await ordersRepo.GetAllAllergiesAsync(dvIds, barIds),
            NumOfFoodType = await ordersRepo.GetAllFoodTypesAsync(dvIds, barIds),
            NumOfGroups = await ordersRepo.GetAllByGroupsAsync(dvIds, barIds),
            NumOfDietaryRules = await ordersRepo.GetAllDietaryRules(dvIds, barIds),
            AllergiesAndDietaryRulesTotal = ordersRepo.GetNumOfOrdersWithAllergies(dvIds, barIds),
            HelpersBar = await ordersRepo.CountAllForDvsAndItemAsync(null, barIds, new List<int>() { ItemTypes.BARHELFER }),
            HelpersBarCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.BARHELFER }),
            HelpersDv = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.DIOEZESANHELFER }),
            HelpersDvCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.DIOEZESANHELFER }),
            HelpersProject = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.PROJEKTHELFER }),
            HelpersProjectCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.PROJEKTHELFER }),
            HelpersTeam = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.PROJEKTTEAM }),
            HelpersTeamCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.PROJEKTTEAM }),
            HelpersConstructionDismantling = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.AUF_ABBAUHELFER }),
            HelpersConstructionDismantlingCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, new List<int>() { ItemTypes.AUF_ABBAUHELFER }),
            Guests = await ordersRepo.CountAllForDvsAndItemAsync(dvIds, null, ItemTypes.GAESTE),
            GuestsCheckedIn = await ordersRepo.CountAllCheckedInForDvsAndItemAsync(dvIds, null, ItemTypes.GAESTE ),
        };
        return result;
    }
}
