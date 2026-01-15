using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class OrderCsvResponseExtensions
{
    public static OrderResponseDto ToOrderResponseDto(this PrismaOrder order)
    {
        return new OrderResponseDto
        {
            Name = order.Name,
            Allergies = order.Allergies,
            AllergiesOthers = order.AllergiesOthers,
            Comments = order.Comments,
            DateOfArrival = order.DateOfArrival,
            DateOfDeparture = order.DateOfDeparture,
            DateOfBirth = order.DateOfBirth,
            DietaryRule = order.DietaryRule,
            Email = order.Email,
            FoodType = order.FoodType,
            Group = order.Group,
            GroupOther = order.GroupOther,
            Item = order.Item,
            MembershipNumber = order.MembershipNumber,
            OrderDate = order.OrderDate,
            Code = order.Code,
            DioezesanverbandId = order.DioezesanverbandId,
            DioezesanverbandName = order.DioezesanverbandName,
            HasAllergiesOrDietaryRules = order.HasAllergiesOrDietaryRules,
            Id = order.Id,
            ToBeContactedForFoodReasons = order.ToBeContactedForFoodReasons,
            BarName = order.BarName,
            IsCheckedIn = order.IsCheckedIn,
            TransportationMethod = order.TransportationMethod,
            FirstMealOnSite = order.FirstMealOnSite,
            LastMealOnSite = order.LastMealOnSite
        };
    }

    public static IEnumerable<OrderResponseDto> ToOrderResponseDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToOrderResponseDto());
    }
}
