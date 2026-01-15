namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class OrderExcelDtoMap
{
    public static Dictionary<string, Func<OrderCsvDto, string>> GetMapping()
    {
        return new Dictionary<string, Func<OrderCsvDto, string>>
        {
            { "Anmeldedatum", o => o.OrderDate },
            { "Art", o => o.Item },
            { "E-Mail", o => o.Email },
            { "Name", o => o.Name },
            // { "Adresse", o => o.Address },
            { "Geburtsdatum", o => o.DateOfBirth },
            { "DPSG-Mitgliedsnummer", o => o.MembershipNumber },
            { "Diözesanverband", o => o.Dioezesanverband },
            { "Kochgruppe", o => o.CookingGroup },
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
        };
    }
}
