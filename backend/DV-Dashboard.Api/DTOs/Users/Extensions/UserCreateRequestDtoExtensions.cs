using DvDashboard.Database.Entities;

namespace DvDashboard.Api.DTOs.Users.Extensions;

public static class UserCreateRequestDtoExtensions
{
    public static ApplicationUser ToApplicatonUser(this UserCreateRequestDto user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        var result = new ApplicationUser
        {
            Id = new Guid(),
            Name = user.Name,
            Email = user.Email ?? "",
            UserName = user.Email
        };

        return result;
    }

    public static IEnumerable<ApplicationUser> ToApplicationUserList(this IEnumerable<UserCreateRequestDto> users)
    {
        return users.Select(user => user.ToApplicatonUser());
    }
}
