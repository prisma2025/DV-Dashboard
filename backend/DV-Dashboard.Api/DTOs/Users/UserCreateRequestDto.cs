using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Users;

public class UserCreateRequestDto
{
    public string Name { get; set; }
    public string Email { get; set; }
}
