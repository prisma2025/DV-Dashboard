namespace DvDashboard.Api.Database.Entities;

public class CookingGroup
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Dioezesanverband> Dioezesanverbands { get; set; }
    public List<int>? BarIds { get; set; }
    public bool IncludeProjektTeamAndHelpers { get; set; }
}
