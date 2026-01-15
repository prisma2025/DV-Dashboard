namespace DvDashboard.Api.DTOs.Orders;

public class StaffOrderCsvDto: OrderCsvDto
{
    public string WorkingGroup { get; set; }
    public string AssignedTask { get; set; }
    public string AssignedTaskOther { get; set; }
    public string MedicalSkills { get; set; }
    public string CanDriveLoader { get; set; }
    public string CanDriveForklift { get; set; }
    public string CanLeadGroups { get; set; }
    public string SkillsOther { get; set; }
    public string FirstMealOnSite { get; set; }
    public string LastMealOnSite { get; set; }
}
