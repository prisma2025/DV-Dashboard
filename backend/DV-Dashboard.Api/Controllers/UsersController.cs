using DvDashboard.Api.DTOs.Users;
using DvDashboard.Api.DTOs.Users.Extensions;
using DvDashboard.Api.Services.Interfaces;
using DvDashboard.Database.Entities;
using DvDashboard.Database.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class UsersController : Controller
{
    private readonly IUsersService usersService;

    public UsersController(IUsersService usersService)
    {
        this.usersService = usersService;
    }

    [HttpGet]
    public ActionResult<List<UserReturnDto>> GetAll()
    {
        List<ApplicationUser> users = usersService.GetAll();
        List<UserReturnDto> result = users.ToUserReturnDtoList().ToList();
        
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserReturnDto>> GetById([FromRoute] Guid id)
    {
        ApplicationUser user = await usersService.GetByIdAsync(id);
        UserReturnDto result = user.ToUserReturnDto();

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UserUpdateRequestDto updatedUser)
    {
        try
        {
            var user = updatedUser.ToApplicationUser();
            user.Id = id;
            await usersService.UpdateAsync(user);

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<UserReturnDto>> AddNewUserAsync([FromBody] UserCreateRequestDto newUser)
    {
        try
        {
            var appUser = newUser.ToApplicatonUser();
            await usersService.AddAsync(appUser);

            return Created();
        }
        catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync([FromRoute] Guid id)
    {
        try
        {
            await usersService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/roles")]
    public async Task<ActionResult> AddToRolesAsync([FromRoute] Guid id, [FromBody] UserAddToRolesRequestDto request)
    {
        try
        {
            await usersService.AddToRolesAsync(id, request.RoleIds, request.CookingGroupId);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}/roles")]
    public async Task<ActionResult<List<string>>> GetRolesForUserAsync([FromRoute] Guid id)
    {
        try
        {
            var roles = await usersService.GetRolesForUserAsync(id);
            return Ok(roles);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/resendConfirmation")]
    public async Task<ActionResult> ResendConfirmationEmailForUserAsync([FromRoute] Guid id)
    {
        try
        {
            await usersService.ResendConfirmationLink(id);
            return Ok();
        }
        catch(Exception ex)
        {
            return BadRequest(ex.Message);    
        }
    }
}
