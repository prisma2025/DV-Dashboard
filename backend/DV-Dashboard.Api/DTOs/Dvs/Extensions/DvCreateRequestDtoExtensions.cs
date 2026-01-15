using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Dvs.Extensions;

public static class DvCreateRequestDtoExtensions
{
    public static Dioezesanverband ToDioezesanverband(this DvCreateRequestDto dto)
    {
        return new Dioezesanverband()
        {
            Id = dto.Id,
            Name = dto.Name,
        };
    }

    public static IEnumerable<Dioezesanverband> ToDioezesanverbandList(this IEnumerable<DvCreateRequestDto> dto)
    {
        return dto.Select(d => d.ToDioezesanverband());
    }
}
