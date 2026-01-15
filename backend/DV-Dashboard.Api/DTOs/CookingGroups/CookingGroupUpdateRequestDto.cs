namespace DvDashboard.Api.DTOs.CookingGroups;

public class CookingGroupUpdateRequestDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<int> DioezesanverbandIds { get; set; }
    public List<int>? BarIds { get; set; }
    public bool IncludeProjektTeamAndHelpers { get; set; }
}
