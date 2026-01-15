using DvDashboard.Database.Entities;

namespace DvDashboard.Api.DTOs.Roles.Extensions;

public static class RoleResponseDtoExtensions
{
    public static RoleResponseDto ToRoleResponseDto(this ApplicationRole role)
    {
        if (role == null)
            throw new ArgumentNullException(nameof(role));

        var result = new RoleResponseDto()
        {
            Id = role.Id,
            Name = role.Name,
        };

        return result;
    }

    public static IEnumerable<RoleResponseDto> ToRoleResponseDtoList(this IEnumerable<ApplicationRole> roles)
    {
        return roles.Select(user => user.ToRoleResponseDto());
    }
}
