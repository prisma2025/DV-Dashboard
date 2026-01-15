namespace DvDashboard.Api.Database.Entities;

public class Workshop
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int TotalPlaces { get; set; }
    public int PlacesAvailable { get; set; }
}
