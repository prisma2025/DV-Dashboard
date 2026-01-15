namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class StaffFoodExcelDtoMap
{

    public static Dictionary<string, Func<StaffFoodExcelDto, string>> GetMapping()
    {
        return new Dictionary<string, Func<StaffFoodExcelDto, string>>
        {
            { "Datum", o => o.Date },
            { "Mahlzeit", o => o.Meal },
            { "Diözesanhelfer*innen", o => o.DvHelpers },
            { "Projekthelfer*innen", o => o.ProjectHelpers },
            { "Bar-/Café-Helfer*innen", o => o.BarHelpers },
            { "Projekt-Team", o => o.Team },
            { "Auf- und Abbau-Helfer*innen", o => o.ConstructionDismantlingHelpers },
            { "Gäste (m. Übernachtung)", o => o.Guests },
        };
    }
}

