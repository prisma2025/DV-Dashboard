using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class SkilltimeOrderCsvResponseExtensions
{
    public static SkilltimeOrderResponseDto ToSkilltimeOrderResponseDto(this PrismaOrder order)
    {
        return new SkilltimeOrderResponseDto
        {
            Name = order.Name,
            DateOfArrival = order.DateOfArrival,
            DateOfDeparture = order.DateOfDeparture,
            Email = order.Email,
            Item = order.Item,
            DioezesanverbandId = order.DioezesanverbandId,
            DioezesanverbandName = order.DioezesanverbandName,
            Id = order.Id,
            MySkillIs = order.MySkillIs,
            SkillTimeslot = order.SkillTimeslot,
            SkillPlace = order.SkillPlace,
            SkillContact = order.SkillContact,
            AnotherSkill = order.AnotherSkill,
            MySecondSkillIs = order.MySecondSkillIs,
            SkillSecondTimeslot = order.SkillSecondTimeslot,
            SkillSecondPlace = order.SkillSecondPlace
        };
    }

    public static IEnumerable<SkilltimeOrderResponseDto> ToSkilltimeOrderResponseDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToSkilltimeOrderResponseDto());
    }
}
