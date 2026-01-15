using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.CookingGroups;
using DvDashboard.Api.DTOs.CookingGroups.Extensions;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class CookingGroupsController : Controller
{
    private readonly ICookingGroupRepository cookingGroupRepo;
    private readonly IDioezesanverbandRepository dvRepo;

    public CookingGroupsController(ICookingGroupRepository cookingGroupRepo, IDioezesanverbandRepository dvRepo)
    {
        this.cookingGroupRepo = cookingGroupRepo;
        this.dvRepo = dvRepo;
    }

    [HttpGet]
    public ActionResult<IEnumerable<CookingGroupResponseDto>> GetAll()
    {
        var results = cookingGroupRepo.GetAll();
        var model = results.ToCookingGroupResponseDtoList();

        return Ok(model);
    }

    [HttpGet("{id}")]
    public ActionResult<CookingGroupResponseDto> GetById(Guid id)
    {
        try
        {
            var cookingGroup = cookingGroupRepo.GetById(id);
            var model = cookingGroup.ToCookingGroupResponseDto();

            return Ok(model);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    public ActionResult Create([FromBody] CookingGroupCreateRequestDto dto)
    {
        if (dto == null)
        {
            return BadRequest(new { message = "Invalid data provided." });
        }

        try
        {
            var allDvs = dvRepo.GetAll();
            var cookingGroup = dto.ToCookingGroup(allDvs);

            cookingGroupRepo.Add(cookingGroup);
            return CreatedAtAction(nameof(GetById), new { id = cookingGroup.Id }, cookingGroup);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public ActionResult Update(Guid id, [FromBody] CookingGroupUpdateRequestDto dto)
    {
        if (dto == null)
        {
            return BadRequest(new { message = "Invalid data" });
        }

        try
        {
            var allDvs = dvRepo.GetAll();

            var cookingGroup = dto.ToCookingGroup(allDvs);
            cookingGroup.Id = id;
            cookingGroupRepo.Update(cookingGroup);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(Guid id)
    {
        try
        {
            cookingGroupRepo.Delete(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
