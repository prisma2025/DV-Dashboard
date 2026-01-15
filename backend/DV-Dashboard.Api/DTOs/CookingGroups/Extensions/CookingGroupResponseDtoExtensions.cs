using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.CookingGroups.Extensions;

public static class CookingGroupResponseDtoExtensions
{
    public static CookingGroupResponseDto ToCookingGroupResponseDto(this CookingGroup cookingGroup)
    {
        return new CookingGroupResponseDto()
        {
            Id = cookingGroup.Id,
            Name = cookingGroup.Name,
            Description = cookingGroup.Description,
            Dioezesanverbands = cookingGroup.Dioezesanverbands,
            BarIds = cookingGroup.BarIds,
            IncludeProjektTeamAndHelpers = cookingGroup.IncludeProjektTeamAndHelpers
        };
    }

    public static IEnumerable<CookingGroupResponseDto> ToCookingGroupResponseDtoList(this IEnumerable<CookingGroup> cookingGroups)
    {
        return cookingGroups.Select(c => c.ToCookingGroupResponseDto());
    }
}
