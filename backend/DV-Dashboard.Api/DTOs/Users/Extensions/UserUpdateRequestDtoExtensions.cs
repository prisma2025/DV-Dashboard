using DvDashboard.Database.Entities;

namespace DvDashboard.Api.DTOs.Users.Extensions;

public static class UserUpdateRequestDtoExtensions
{
    public static ApplicationUser ToApplicationUser(this UserUpdateRequestDto user)
    {
        return new ApplicationUser
        {
            UserName = user.Email,
            Name = user.Name,
            Email = user.Email
        };
    }
}
