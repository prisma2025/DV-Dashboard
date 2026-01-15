namespace DvDashboard.Api.DTOs.Orders;

public class OrderResponseDto
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public DateTime OrderDate { get; set; }
    public int Item { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string DateOfBirth { get; set; } 
    public string MembershipNumber { get; set; }
    public int DioezesanverbandId { get; set; } 
    public string DioezesanverbandName { get; set; }
    public string Group { get; set; }
    public string GroupOther { get; set; }
    public string FoodType { get; set; }
    public bool HasAllergiesOrDietaryRules { get; set; } 
    public string DietaryRule { get; set; }
    public List<string> Allergies { get; set; }
    public string AllergiesOthers { get; set; }
    public bool ToBeContactedForFoodReasons { get; set; }
    public DateTime DateOfArrival { get; set; }
    public DateTime DateOfDeparture { get; set; }
    public string? FirstMealOnSite { get; set; }
    public string? LastMealOnSite { get; set; }
    public string TransportationMethod { get; set; }
    public string Comments { get; set; }
    public string? BarName { get; set; }
    public bool IsCheckedIn { get; set; }
}
