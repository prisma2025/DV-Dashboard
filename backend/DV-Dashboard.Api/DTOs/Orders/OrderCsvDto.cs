namespace DvDashboard.Api.DTOs.Orders;

public class OrderCsvDto
{
    public string OrderDate { get; set; }
    public string Item { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    // public string Address { get; set; }
    public string DateOfBirth { get; set; }
    public string MembershipNumber { get; set; }
    public string Dioezesanverband { get; set; }
    public string Group { get; set; }
    public string GroupOther { get; set; }
    public string FoodType { get; set; }
    public string DietaryRule { get; set; }
    public string Allergies { get; set; }
    public string AllergiesOthers { get; set; }
    public string DateOfArrival { get; set; }
    public string DateOfDeparture { get; set; }
    public string Comments { get; set; }
    public string CookingGroup { get; set; }
    public string TransportationMethod { get; set; }
}
