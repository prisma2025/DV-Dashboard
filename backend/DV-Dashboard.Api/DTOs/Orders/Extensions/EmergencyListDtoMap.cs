namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class EmergencyListDtoMap
{
    public static Dictionary<string, Func<EmergencyListDto, string>> GetMapping()
    {
        return new Dictionary<string, Func<EmergencyListDto, string>>
        {
            { "Art", o => o.Item },
            { "Name", o => o.Name },
            { "E-Mail", o => o.Email },
            { "Telefonnummer", o => o.Phone },
            { "Geburtsdatum", o => o.DateOfBirth },
            { "Diözesanverband", o => o.Dioezesanverband },
            { "Kochgruppe", o => o.CookingGroup },
            { "Gruppierung", o => o.Group },
            { "Gruppierung (sonst.)", o => o.GroupOther },
            { "Anreisedatum", o => o.DateOfArrival },
            { "Abreisedatum", o => o.DateOfDeparture },
            { "Anreiseart", o => o.TransportationMethod },
        };
    }
}
