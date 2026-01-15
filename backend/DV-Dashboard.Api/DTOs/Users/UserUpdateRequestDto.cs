using DvDashboard.Database.Entities;

namespace DvDashboard.Api.DTOs.Users;

public class UserUpdateRequestDto
{
    public string Name { get; set; }
    public string Email { get; set; }
}