using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Utils;
using System.Text;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class SkilltimeOrderCsvDtoExtensions
{
    public static SkilltimeOrderCsvDto ToSkilltimeOrderCsvDto(this PrismaOrder order)
    {
        return new SkilltimeOrderCsvDto
        {
            Item = ItemTypes.getProductNameForItemId(order.Item),
            Email = order.Email,
            Name = order.Name,
            DateOfArrival = order.DateOfArrival.ToString("dd.MM.yyyy"),
            DateOfDeparture = order.DateOfDeparture.ToString("dd.MM.yyyy"),
            MySkillIs = order.MySkillIs ?? "",
            SkillTimeslot = order.SkillTimeslot ?? "",
            SkillPlace = order.SkillPlace ?? "",
            SkillContact = order.SkillContact ?? "",
            AnotherSkill = order.AnotherSkill == true ? "Ja" : "Nein",
            MySecondSkillIs = order.MySecondSkillIs ?? "",
            SkillSecondTimeslot = order.SkillSecondTimeslot ?? "",
            SkillSecondPlace = order.SkillSecondPlace ?? "",
            DioezesanverbandName = order.DioezesanverbandName
        };
    }

    public static IEnumerable<SkilltimeOrderCsvDto> ToSkilltimeOrderCsvDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToSkilltimeOrderCsvDto());
    }
}

