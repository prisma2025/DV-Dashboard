using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class StaffOrderCsvResponseExtensions
{
    public static StaffOrderResponseDto ToStaffOrderResponseDto(this PrismaOrder order)
    {
        return new StaffOrderResponseDto
        {
            Name = order.Name,
            Allergies = order.Allergies,
            AllergiesOthers = order.AllergiesOthers,
            Comments = order.Comments,
            DateOfArrival = order.DateOfArrival,
            DateOfDeparture = order.DateOfDeparture,
            TransportationMethod = order.TransportationMethod,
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
            WorkingGroup = order.WorkingGroup,
            AssignedTask = order.AssignedTask,
            AssignedTaskOther = order.AssignedTaskOther,
            MedicalSkills = order.MedicalSkills,
            CanDriveLoader = order.CanDriveLoader,
            CanDriveForklift = order.CanDriveForklift,
            CanLeadGroups = order.CanLeadGroups,
            SkillsOther = order.SkillsOther,
            FirstMealOnSite = order.FirstMealOnSite,
            LastMealOnSite = order.LastMealOnSite,
            IsCheckedIn = order.IsCheckedIn,
        };
    }

    public static IEnumerable<StaffOrderResponseDto> ToStaffOrderResponseDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToStaffOrderResponseDto());
    }
}
