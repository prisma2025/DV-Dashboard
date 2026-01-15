using CsvHelper.Configuration;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class StaffOrderCsvDtoMap : ClassMap<StaffOrderCsvDto>
{
    public StaffOrderCsvDtoMap()
    {
        Map(m => m.OrderDate).Name("Anmeldedatum");
        Map(m => m.Item).Name("Art");
        Map(m => m.Email).Name("E-Mail");
        Map(m => m.Name).Name("Name");
        Map(m => m.DateOfBirth).Name("Geburtsdatum");
        Map(m => m.MembershipNumber).Name("DPSG-Mitgliedsnummer");
        Map(m => m.Dioezesanverband).Name("Diözesanverband");
        Map(m => m.Group).Name("Gruppierung");
        Map(m => m.GroupOther).Name("Gruppierung (sonst.)");
        Map(m => m.FoodType).Name("Ernährung");
        Map(m => m.DietaryRule).Name("Speisegebot");
        Map(m => m.Allergies).Name("Allergien");
        Map(m => m.AllergiesOthers).Name("Allergien (sonst.)");
        Map(m => m.DateOfArrival).Name("Anreisedatum");
        Map(m => m.DateOfDeparture).Name("Abreisedatum");
        Map(m => m.TransportationMethod).Name("Art d. Anreise");
        Map(m => m.Comments).Name("Kommentar");
        Map(m => m.WorkingGroup).Name("Arbeitsgruppe");
        Map(m => m.AssignedTask).Name("Feste Aufgabe");
        Map(m => m.AssignedTaskOther).Name("Andere feste Aufgabe/Rolle");
        Map(m => m.MedicalSkills).Name("Sanitäts- oder Rettungsdienstliche Kenntnisse");
        Map(m => m.CanDriveLoader).Name("Darf Radlader fahren");
        Map(m => m.CanDriveForklift).Name("Darf Gabelstapler fahren");
        Map(m => m.CanLeadGroups).Name("Kann kleine Gruppen gut führen");
        Map(m => m.SkillsOther).Name("Weitere Skills/Berechtigungen");
        Map(m => m.FirstMealOnSite).Name("Erstes Essen am Platz");
        Map(m => m.LastMealOnSite).Name("Letztes Essen am Platz");
    }
}
