using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class StaffOrderCsvDtoExtensions
{
    public static StaffOrderCsvDto ToStaffOrderCsvDto(this PrismaOrder order)
    {
        return new StaffOrderCsvDto
        {
            Name = order.Name,
            Allergies = String.Join(", ", order.Allergies),
            AllergiesOthers = order.AllergiesOthers,
            Comments = order.Comments,
            DateOfArrival = order.DateOfArrival.ToString("dd.MM.yyyy"),
            DateOfDeparture = order.DateOfDeparture.ToString("dd.MM.yyyy"),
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
            WorkingGroup = order.WorkingGroup ?? "",
            AssignedTask = order.AssignedTask ?? "",
            AssignedTaskOther = order.AssignedTaskOther ?? "",
            MedicalSkills = order.MedicalSkills == true ? "Ja" : "Nein",
            CanDriveLoader = order.CanDriveLoader == true ? "Ja" : "Nein",
            CanDriveForklift = order.CanDriveForklift == true ? "Ja" : "Nein",
            CanLeadGroups = order.CanLeadGroups == true ? "Ja" : "Nein",
            SkillsOther = order.SkillsOther ?? "",
            FirstMealOnSite = order.FirstMealOnSite ?? "",
            LastMealOnSite = order.LastMealOnSite ?? ""
        };
    }

    public static IEnumerable<StaffOrderCsvDto> ToStaffOrderCsvDtoList(this IEnumerable<PrismaOrder> orders)
    {
        return orders.Select(order => order.ToStaffOrderCsvDto());
    }
}

