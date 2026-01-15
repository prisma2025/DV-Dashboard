using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Database.Repositories.Interfaces;
using DvDashboard.Api.DTOs.Dvs;
using DvDashboard.Api.DTOs.Dvs.Extensions;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class DvsController : Controller
{
    private readonly IDioezesanverbandRepository dvRepo;

    public DvsController(IDioezesanverbandRepository dvRepo)
    {
        this.dvRepo = dvRepo;
    }

    [HttpGet]
    public ActionResult<IEnumerable<DvResponseDto>> GetAll()
    {
        var results = dvRepo.GetAll();
        var model = results.ToDvResponseDtoList();
        
        return Ok(model);
    }

    [HttpGet("{id}")]
    public ActionResult<DvResponseDto> GetById(int id)
    {
        try
        {
            var dv = dvRepo.GetById(id);
            var model = dv.ToDvResponseDto();

            return Ok(model);
        }catch(Exception ex)
        {
            return NotFound( new { message = ex.Message });
        }
    }

    [HttpPost]
    public ActionResult Create([FromBody] DvCreateRequestDto dv)
    {
        if (dv == null)
        {
            return BadRequest(new { message = "Invalid data provided." });
        }

        try
        {
            var dbModel = dv.ToDioezesanverband();

            dvRepo.Add(dbModel);
            return CreatedAtAction(nameof(GetById), new { id = dv.Id }, dv);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public ActionResult Update(int id, [FromBody] DvUpdateRequestDto dto)
    {
        if (dto == null)
        {
            return BadRequest(new { message = "Invalid data" });
        }

        try
        {
            var dv = dto.ToDioezesanverband();
            dv.Id = id;
            dvRepo.Update(dv);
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
    public ActionResult Delete(int id)
    {
        try
        {
            dvRepo.Delete(id);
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
