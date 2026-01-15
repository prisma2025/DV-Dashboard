using CsvHelper.Configuration;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class OrderCsvDtoMap : ClassMap<OrderCsvDto>
{
    public OrderCsvDtoMap()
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
    }
}
