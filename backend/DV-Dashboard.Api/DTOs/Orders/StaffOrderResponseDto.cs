namespace DvDashboard.Api.DTOs.Orders;

public class StaffOrderResponseDto: OrderResponseDto
{
    public string? WorkingGroup { get; set; } // Frage 156
    public string? AssignedTask { get; set; } // Frage 32
    public string? AssignedTaskOther { get; set; } // Frage 33
    public bool? MedicalSkills { get; set; } // Frage 143
    public bool? CanDriveLoader { get; set; } // Frage 144
    public bool? CanDriveForklift { get; set; } // Frage 145
    public bool? CanLeadGroups { get; set; } // Frage 146
    public string? SkillsOther { get; set; } // Frage 34
}
