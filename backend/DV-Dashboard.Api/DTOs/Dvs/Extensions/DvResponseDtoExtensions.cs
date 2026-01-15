using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Dvs.Extensions;

public static class DvResponseDtoExtensions
{
    public static DvResponseDto ToDvResponseDto(this Dioezesanverband dv)
    {
        return new DvResponseDto()
        {
            Id = dv.Id,
            Name = dv.Name,
        };
    }

    public static IEnumerable<DvResponseDto> ToDvResponseDtoList(this IEnumerable<Dioezesanverband> dvs)
    {
        return dvs.Select(d => d.ToDvResponseDto());
    }
}
