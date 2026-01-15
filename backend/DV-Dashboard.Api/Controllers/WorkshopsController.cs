using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[Route("[controller]")]
[ApiController]
[Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Inhalt)]
public class WorkshopsController:Controller
{
    private readonly IWorkshopsRepository workshopsRepo;

    public WorkshopsController(IWorkshopsRepository workshopsRepo)
    {
        this.workshopsRepo = workshopsRepo;
    }

    [HttpGet]
    public async Task<ActionResult<Workshop>> GetAllAsync()
    {
        var workshops = await workshopsRepo.GetAll();
        return Ok(workshops.OrderBy(w => w.Name));
    }
}
