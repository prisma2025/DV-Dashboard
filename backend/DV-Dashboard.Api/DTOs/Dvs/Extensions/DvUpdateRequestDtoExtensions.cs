using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Dvs.Extensions;

public static class DvUpdateRequestDtoExtensions
{
    public static Dioezesanverband ToDioezesanverband(this DvUpdateRequestDto dto)
    {
        return new Dioezesanverband()
        {
            Name = dto.Name,
        };
    }

    public static IEnumerable<Dioezesanverband> ToDioezesanverbandList(this IEnumerable<DvUpdateRequestDto> dto)
    {
        return dto.Select(d => d.ToDioezesanverband());
    }
}
