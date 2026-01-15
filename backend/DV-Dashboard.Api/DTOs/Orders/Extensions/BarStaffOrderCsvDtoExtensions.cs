using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class BarStaffOrderCsvDtoExtensions
{
    public static BarStaffOrderCsvDto ToBarStaffOrderCsvDto(this PrismaOrder order)
    {
        return new BarStaffOrderCsvDto
        {
            Name = order.Name,
            Allergies = String.Join(", ", order.Allergies),
            AllergiesOthers = order.AllergiesOthers,
            Comments = order.Comments,
            DateOfArrival = order.DateOfArrival.ToString("dd.MM.yyyy"),
            DateOfDeparture = order.DateOfDeparture.ToString("dd.MM.yyyy"),
            TransportationMethod = order.TransportationMethod,
            DateOfBirth = order.DateOfBirth,
            DietaryRule = order.DietaryRule,
            Dioezesanverband = order.DioezesanverbandName,
            Email = order.Email,
            FoodType = order.FoodType,
            Group = order.Group,
            GroupOther = order.GroupOther,
            Item = ItemTypes.getProductNameForItemId(order.Item),
            MembershipNumber = order.MembershipNumber,
            OrderDate = order.OrderDate.ToString("dd.MM.yyyy HH:mm"),
            BarName = order.BarName ?? "",
            FirstMealOnSite = order.FirstMealOnSite ?? "",
            LastMealOnSite = order.LastMealOnSite ?? ""
        };
    }

    public static IEnumerable<BarStaffOrderCsvDto> ToBarStaffOrderCsvDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToBarStaffOrderCsvDto());
    }
}

