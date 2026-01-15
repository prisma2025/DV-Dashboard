namespace DvDashboard.Api.DTOs.Stats;

public class OrderStatsReturnDto
{
    public string GroupName { get; set; }
    public int OrdersTotal { get; set; }
    public int OrdersTotalCheckedIn { get; set; }
    public int OrdersParticipants { get; set; }
    public int OrdersParticipantsCheckedIn { get; set; }
    public int OrdersHelpers { get; set; }
    public int OrdersHelpersCheckedIn { get; set; }
    public int OrdersChildren { get; set; }
    public int OrdersChildrenCheckedIn { get; set; }
    public int OrdersLastTwoWeeks { get; set; }
    public int HelpersDv { get; set; }
    public int HelpersDvCheckedIn { get; set; }
    public int HelpersBar { get; set; }
    public int HelpersBarCheckedIn { get; set; }
    public int HelpersProject { get; set; }
    public int HelpersProjectCheckedIn { get; set; }
    public int HelpersTeam { get; set; }
    public int HelpersTeamCheckedIn { get; set; }
    public int HelpersConstructionDismantling { get; set; }
    public int HelpersConstructionDismantlingCheckedIn { get; set; }
    public int Guests { get; set; }
    public int GuestsCheckedIn { get; set; }
    public Dictionary<DateTime, int> OrdersByDay { get; set; }
    public Dictionary<string, int> NumOfAllergies { get; set; }
    public Dictionary<string, int> NumOfFoodType { get; set; }
    public Dictionary<string, int> NumOfGroups { get; set; }
    public Dictionary<string, int> NumOfDietaryRules { get; set; }
    // public Dictionary<string, int> NumOfZipCodes { get; set; }
    public int AllergiesAndDietaryRulesTotal { get; set; }
}
