namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class StaffOrderExcelDtoMap
{
    public static Dictionary<string, Func<StaffOrderCsvDto, string>> GetMapping()
    {
        return new Dictionary<string, Func<StaffOrderCsvDto, string>>
        {
            { "Anmeldedatum", o => o.OrderDate },
            { "Art", o => o.Item },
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
            { "Arbeitsgruppe", o => o.WorkingGroup },
            { "Feste Aufgabe", o => o.AssignedTask },
            { "Andere feste Aufgabe/Rolle", o => o.AssignedTaskOther },
            { "Sanitäts- oder Rettungsdienstliche Kenntnisse", o => o.MedicalSkills },
            { "Darf Radlader fahren", o => o.CanDriveLoader },
            { "Darf Gabelstapler fahren", o => o.CanDriveForklift },
            { "Kann kleine Gruppen gut führen", o => o.CanLeadGroups },
            { "Weitere Skills/Berechtigungen", o => o.SkillsOther },
            { "Erstes Essen am Platz", o => o.FirstMealOnSite },
            { "Letztes Essen am Platz", o => o.LastMealOnSite }
        };
    }
}

