using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.CookingGroups.Extensions;

public static class CookingGroupCreateRequestDtoExtensions
{
    public static CookingGroup ToCookingGroup(this CookingGroupCreateRequestDto dto, IEnumerable<Dioezesanverband> dvs)
    {
        return new CookingGroup()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Dioezesanverbands = dvs
                .Where(dv => dto.DioezesanverbandIds.Contains(dv.Id))
                .ToList(),
            BarIds = dto.BarIds,
            IncludeProjektTeamAndHelpers = dto.IncludeProjektTeamAndHelpers,
        };
    }

    public static IEnumerable<CookingGroup> ToCookingGroupList(this IEnumerable<CookingGroupCreateRequestDto> dto, IEnumerable<Dioezesanverband> dvs)
    {
        return dto.Select(g => g.ToCookingGroup(dvs));
    }
}
