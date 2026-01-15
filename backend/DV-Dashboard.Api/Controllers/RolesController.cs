using DvDashboard.Api.DTOs.Roles;
using DvDashboard.Api.DTOs.Roles.Extensions;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class RolesController : Controller
{
    private readonly RoleManager<ApplicationRole> roleManager;

    public RolesController(RoleManager<ApplicationRole> roleManager)
    {
        this.roleManager = roleManager;
    }

    [HttpGet]
    public ActionResult<List<RoleResponseDto>> Get()
    {
        var roles = roleManager.Roles.ToList();
        var model = roles.ToRoleResponseDtoList();

        return Ok(model);
    }
}
