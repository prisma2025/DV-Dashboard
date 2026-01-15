namespace DvDashboard.Api.DTOs.Users;

public class UserReturnDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public bool EmailConfirmed { get; set; }
    public Guid CookingGroupId { get; set; }
    public string CookingGroupName { get; set; }
}
