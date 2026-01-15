using DvDashboard.Database.Entities;

namespace DvDashboard.Api.DTOs.Users.Extensions;

public static class UserReturnDtoExtensions
{
    public static UserReturnDto ToUserReturnDto(this ApplicationUser user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));
        
        var result = new UserReturnDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email ?? "",
            EmailConfirmed = user.EmailConfirmed,
            CookingGroupId = user.CookingGroup?.Id ?? Guid.Empty,
            CookingGroupName = user.CookingGroup?.Name ?? ""
        };

        return result;
    }

    public static IEnumerable<UserReturnDto> ToUserReturnDtoList(this IEnumerable<ApplicationUser> users)
    {
        return users.Select(user => user.ToUserReturnDto());
    }
}
