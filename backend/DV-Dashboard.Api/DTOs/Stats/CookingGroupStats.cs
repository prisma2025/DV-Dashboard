namespace DvDashboard.Api.DTOs.Stats;

public class CookingGroupStats
{
    public int NumParticipantsAndHelpersTotal { get; set; }
    public int NumOfDvParticipants { get; set; }
    public int NumOfBarHelpers { get; set; }
    public int NumOfProjectTeamAndHelpers { get; set; }
    public Dictionary<DateOnly,PresenceDayStats> PresenceDayStats { get; set; }
}

public class PresenceDayStats
{
    public int OmnivorePresent { get; set; }
    public int VegetarianPresent { get; set; }
    public int VeganPresent { get; set; }
}
