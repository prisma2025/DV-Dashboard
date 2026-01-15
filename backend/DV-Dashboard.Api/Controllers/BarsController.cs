using DvDashboard.Api.DTOs.Bars;
using DvDashboard.Api.Utils;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin + ", " + UserRoles.Bundesamt + ", " + UserRoles.Verpflegung)]
public class BarsController : Controller
{
    [HttpGet]
    public ActionResult<List<Bar>> GetAll()
    {
        List<Bar> result = PrismaBars.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public ActionResult<Bar> GetBar(int id) 
    {
        Bar? result = PrismaBars.GetById(id);
        if(result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}
