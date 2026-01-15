using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class GuestOrderCsvDtoExtensions
{
    public static GuestOrderCsvDto ToGuestOrderCsvDto(this PrismaOrder order)
    {
        return new GuestOrderCsvDto
        {
            Name = order.Name,
            Allergies = String.Join(", ", order.Allergies),
            AllergiesOthers = order.AllergiesOthers,
            Comments = order.Comments,
            DateOfArrival = order.DateOfArrival.ToString("dd.MM.yyyy"),
            DateOfDeparture = order.DateOfDeparture.ToString("dd.MM.yyyy"),
            DietaryRule = order.DietaryRule,
            Email = order.Email,
            FoodType = order.FoodType,
            Item = ItemTypes.getProductNameForItemId(order.Item),
            OrderDate = order.OrderDate.ToString("dd.MM.yyyy HH:mm"),
            FirstMealOnSite = order.FirstMealOnSite ?? "",
            LastMealOnSite = order.LastMealOnSite ?? ""
        };
    }

    public static IEnumerable<GuestOrderCsvDto> ToGuestOrderCsvDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToGuestOrderCsvDto());
    }
}
