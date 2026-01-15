namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class GuestOrderExcelDtoMap
{
    public static Dictionary<string, Func<GuestOrderCsvDto, string>> GetMapping()
    {
        return new Dictionary<string, Func<GuestOrderCsvDto, string>>
        {
            { "Anmeldedatum", o => o.OrderDate },
            { "Art", o => o.Item },
            { "E-Mail", o => o.Email },
            { "Name", o => o.Name },
            { "Ernährung", o => o.FoodType },
            { "Speisegebot", o => o.DietaryRule },
            { "Allergien", o => o.Allergies },
            { "Allergien (sonst.)", o => o.AllergiesOthers },
            { "Anreisedatum", o => o.DateOfArrival },
            { "Abreisedatum", o => o.DateOfDeparture },
            { "Kommentar", o => o.Comments },
            { "Erstes Essen am Platz", o => o.FirstMealOnSite },
            { "Letztes Essen am Platz", o => o.LastMealOnSite },
        };
    }
}
