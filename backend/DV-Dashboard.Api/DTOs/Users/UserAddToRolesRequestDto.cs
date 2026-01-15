namespace DvDashboard.Api.DTOs.Users;

public class UserAddToRolesRequestDto
{
    public List<Guid> RoleIds { get; set; }
    public Guid? CookingGroupId { get; set; }
}
