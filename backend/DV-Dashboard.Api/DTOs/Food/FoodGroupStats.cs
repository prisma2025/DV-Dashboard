namespace DvDashboard.Api.DTOs.Food;

public class FoodGroupStats
{
    public string GroupName { get; set; }
    public string GroupType { get; set; }
    public Guid GroupId { get; set; }
    public Dictionary<string,int> NumOfFoodType { get; set; }
    public Dictionary<string,int> NumOfDietaryRules { get; set; }
    public Dictionary<string,int> NumOfAllergies { get; set; }
}
