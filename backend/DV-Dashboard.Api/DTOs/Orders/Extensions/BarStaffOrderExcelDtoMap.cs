namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class BarStaffOrderExcelDtoMap
{
    public static Dictionary<string, Func<BarStaffOrderCsvDto, string>> GetMapping()
    {
        return new Dictionary<string, Func<BarStaffOrderCsvDto, string>>
        {
            { "Anmeldedatum", o => o.OrderDate },
            { "Art", o => o.Item },
            { "Bar/Café", o => o.BarName },
            { "E-Mail", o => o.Email },
            { "Name", o => o.Name },
            { "Geburtsdatum", o => o.DateOfBirth },
            { "DPSG-Mitgliedsnummer", o => o.MembershipNumber },
            { "Diözesanverband", o => o.Dioezesanverband },
            { "Gruppierung", o => o.Group },
            { "Gruppierung (sonst.)", o => o.GroupOther },
            { "Ernährung", o => o.FoodType },
            { "Speisegebot", o => o.DietaryRule },
            { "Allergien", o => o.Allergies },
            { "Allergien (sonst.)", o => o.AllergiesOthers },
            { "Anreisedatum", o => o.DateOfArrival },
            { "Abreisedatum", o => o.DateOfDeparture },
            { "Art d. Anreise", o => o.TransportationMethod },
            { "Kommentar", o => o.Comments },
            { "Erstes Essen am Platz", o => o.FirstMealOnSite },
            { "Letztes Essen am Platz", o => o.LastMealOnSite },
        };
    }
}
