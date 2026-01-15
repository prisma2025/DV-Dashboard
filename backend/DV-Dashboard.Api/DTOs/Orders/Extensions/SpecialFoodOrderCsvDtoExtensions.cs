using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class SpecialFoodOrderCsvDtoExtensions
{
    public static SpecialFoodOrderCsvDto ToSpecialFoodOrderCsvDto(this PrismaOrder order)
    {
        return new SpecialFoodOrderCsvDto
        {
            Code = order.Code,
            Name = order.Name,
            Allergies = String.Join(", ", order.Allergies),
            AllergiesOthers = order.AllergiesOthers,
            Comments = order.Comments,
            DateOfArrival = order.DateOfArrival.ToString("dd.MM.yyyy"),
            DateOfDeparture = order.DateOfDeparture.ToString("dd.MM.yyyy"),
            DietaryRule = order.DietaryRule,
            Dioezesanverband = order.DioezesanverbandName,
            Email = order.Email,
            FoodType = order.FoodType,
            Group = order.Group,
            GroupOther = order.GroupOther,
            Item = ItemTypes.getProductNameForItemId(order.Item),
            OrderDate = order.OrderDate.ToString("dd.MM.yyyy HH:mm"),
            ToBeContactedForFoodReasons = order.ToBeContactedForFoodReasons == true ? "Ja": ""
        };
    }

    public static IEnumerable<SpecialFoodOrderCsvDto> ToSpecialFoodOrderCsvDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToSpecialFoodOrderCsvDto());
    }
}

