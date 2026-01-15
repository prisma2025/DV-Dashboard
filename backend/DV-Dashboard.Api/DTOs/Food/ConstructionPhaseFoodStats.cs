namespace DvDashboard.Api.DTOs.Food;

public class ConstructionPhaseFoodStats
{
    public DateTime Day { get; set; }
    public int NumOmnivore { get; set; }
    public int NumVegetarian { get; set; }
    public int NumVegan { get; set; }
    public string AllergiesOmnivore { get; set; }
    public string AllergiesVegetarian { get; set; }
    public string AllergiesVegan { get; set; }
}
