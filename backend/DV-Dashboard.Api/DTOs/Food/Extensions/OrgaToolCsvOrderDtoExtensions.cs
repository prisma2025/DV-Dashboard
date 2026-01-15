using DocumentFormat.OpenXml.Office.CustomUI;
using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.DTOs.Food;
using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public static class OrgaToolCsvOrderDtoExtensions
{
    public static OrgaToolCsvOrderDto ToOrgaToolCsvOrderDto(this PrismaOrder order, List<CookingGroup> cookingGroups)
    {
        return new OrgaToolCsvOrderDto
        {
            Kennung = order.Code,
            Kochgruppe = GetKochgruppeForOrder(order, cookingGroups),
            Alter = CalculateAgeAtCampFromBirthdate(order.DateOfBirth, order.Item),
            Ernaehrungsweise = GetErnaehrungsweiseComplete(order.FoodType, order.HasAllergiesOrDietaryRules, order.Allergies),
            Kommentar = GetComment(order.HasAllergiesOrDietaryRules, order.AllergiesOthers, order.DietaryRule)
        };
    }

    private static string GetErnaehrungsweiseComplete(string foodType, bool hasAllergiesOrDietaryRules, List<string> allergies)
    {
        if(foodType == "Omnivore (Everything)")
        {
            foodType = "Omnivor (Alles)";
        }
        else if(foodType == "Vegetarian")
        {
            foodType = "Vegetarisch";
        }

        var result = foodType;

        if (hasAllergiesOrDietaryRules)
        {
            if(allergies.Count > 0) 
                result += ", " + string.Join(", ", allergies);
        }

        return result;
    }

    private static string GetComment(bool hasAllergiesOrDietaryRules, string allergiesOthers, string dietaryRule)
    {
        var result = "";

        if (hasAllergiesOrDietaryRules)
        {
            if (!string.IsNullOrEmpty(allergiesOthers))
                result += SanitizeForCsv(allergiesOthers);

            if(!(string.IsNullOrEmpty(dietaryRule) || dietaryRule == "nein"))
            {
                if (!string.IsNullOrEmpty(result))
                {
                    result += "; ";
                }
                
                result += SanitizeForCsv(dietaryRule);
            }
        }

        return result;
    }

    private static string SanitizeForCsv(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        input = input.Trim();
        input = input.Replace("\r", " ").Replace("\n", " ");

        input = input.Replace("\"", "\"\"");

        if (input.Contains(",") || input.Contains(";") || input.Contains("\"") || input.Contains("\n") || input.Contains("\r"))
        {
            input = $"\"{input}\"";
        }

        return input;
    }

    private static string CalculateAgeAtCampFromBirthdate(string dateOfBirthString, int item)
    {
        if (ItemTypes.GAESTE.Contains(item))
        {
            return "25";
        }

        if (String.IsNullOrEmpty(dateOfBirthString)) {
            return "10";
        }

        DateTime dateOfBirth = DateTime.Parse(dateOfBirthString);
        if (dateOfBirth == DateTime.MinValue || dateOfBirth == DateTime.MaxValue) {
            return "25";
        }

        DateTime dateOfCamp = new DateTime(2025,05,01);

        int age = dateOfCamp.Year - dateOfBirth.Year;

        if (dateOfBirth.Date > dateOfCamp.AddYears(-age))
        {
            age--;
        }

        if (age < 0) {
            return "10";
        }

        if(age >= 100)
        {
            return "25";
        }

        return age.ToString();
    }

    private static string GetKochgruppeForOrder(PrismaOrder order, List<CookingGroup> cookingGroups)
    {
        CookingGroup? cookingGroup = null;

        if(order.Item == ItemTypes.BARHELFER)
        {
            if(order.BarId == null)
            {
                return "";
            }

            cookingGroup = cookingGroups.Where(c => c.BarIds != null).FirstOrDefault(c => c.BarIds.Contains(order.BarId.Value));
        }
        else if(order.Item == ItemTypes.PROJEKTHELFER || order.Item == ItemTypes.PROJEKTTEAM)
        {
            cookingGroup = cookingGroups.Where(c => c.IncludeProjektTeamAndHelpers).FirstOrDefault();
        }
        else if (ItemTypes.FUER_DIOEZESE.Contains(order.Item))
        {
            cookingGroup = cookingGroups.FirstOrDefault(c => c.Dioezesanverbands.Any(dv => dv.Id == order.DioezesanverbandId));
        }
        
        if (cookingGroup == null)
        {
            return "";
        }

        return cookingGroup.Name;
    }

    public static IEnumerable<OrgaToolCsvOrderDto> ToOrgaToolCsvOrderDtoList(this IEnumerable<PrismaOrder> orders, List<CookingGroup> cookingGroups)
    {
        return orders.Select(order => order.ToOrgaToolCsvOrderDto(cookingGroups));
    }
}
