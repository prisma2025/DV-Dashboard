using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class EmergencyListDtoExtensions
{
    public static EmergencyListDto ToEmergencyListDto(this PrismaOrder order, List<CookingGroup> cookingGroups)
    {
        return new EmergencyListDto
        {
            Name = order.Name,
            DateOfArrival = order.DateOfArrival.ToString("dd.MM.yyyy"),
            DateOfDeparture = order.DateOfDeparture.ToString("dd.MM.yyyy"),
            DateOfBirth = order.DateOfBirth,
            Dioezesanverband = order.DioezesanverbandName,
            CookingGroup = GetKochgruppe(order.DioezesanverbandId, order.Item, cookingGroups, order.BarId),
            Email = order.Email,
            Group = order.Group,
            GroupOther = order.GroupOther,
            Item = ItemTypes.getProductNameForItemId(order.Item),
            TransportationMethod = order.TransportationMethod,
            Phone = order.Phone,
        };
    }

    private static string GetKochgruppe(int dioezesanverbandId, int item, List<CookingGroup> cookingGroups, int? barId)
    {
        if(item == ItemTypes.PROJEKTHELFER || item == ItemTypes.PROJEKTTEAM)
        {
            var cg = cookingGroups.FirstOrDefault(c => c.IncludeProjektTeamAndHelpers);
            if(cg == null)
            {
                return "";
            }

            return cg.Name;
        }

        if(item == ItemTypes.BARHELFER)
        {
            if(barId == null)
            {
                return "";
            }

            var cg = cookingGroups.FirstOrDefault(c => c.BarIds != null && c.BarIds.Contains(barId.Value));
            if(cg == null)
            {
                return "";
            }

            return cg.Name;
        }

        var cookingGroup = cookingGroups.FirstOrDefault(c => c.Dioezesanverbands.Any(dv => dv.Id == dioezesanverbandId));
        if (cookingGroup == null)
        {
            return "";
        }

        return cookingGroup.Name;
    }

    public static IEnumerable<EmergencyListDto> ToEmergencyListDtoList(this IEnumerable<PrismaOrder> orders, List<CookingGroup> cookingGroups)
    {
        return orders.Select(order => order.ToEmergencyListDto(cookingGroups));
    }
}

