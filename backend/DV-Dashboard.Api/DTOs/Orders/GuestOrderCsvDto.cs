namespace DvDashboard.Api.DTOs.Orders;

public class GuestOrderCsvDto
{
    public string OrderDate { get; set; }
    public string Item { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string FoodType { get; set; }
    public string DietaryRule { get; set; }
    public string Allergies { get; set; }
    public string AllergiesOthers { get; set; }
    public string DateOfArrival { get; set; }
    public string DateOfDeparture { get; set; }
    public string Comments { get; set; }
    public string FirstMealOnSite { get; set; }
    public string LastMealOnSite { get; set; }
}
