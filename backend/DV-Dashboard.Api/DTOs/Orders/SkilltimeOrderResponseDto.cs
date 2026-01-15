namespace DvDashboard.Api.DTOs.Orders;

public class SkilltimeOrderResponseDto
{
    public Guid Id { get; set; }
    public int Item { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public int DioezesanverbandId { get; set; } 
    public string DioezesanverbandName { get; set; }
    public DateTime DateOfArrival { get; set; }
    public DateTime DateOfDeparture { get; set; }
    public string? MySkillIs { get; set; } // Frage 19
    public string? SkillTimeslot { get; set; } // Frage 20
    public string? SkillPlace { get; set; } // Frage 21
    public string? SkillContact { get; set; } // Frage 22
    public bool? AnotherSkill { get; set; } // Frage 23
    public string? MySecondSkillIs { get; set; } // Frage 24
    public string? SkillSecondTimeslot { get; set; } // Frage 25
    public string? SkillSecondPlace { get; set; } // Frage 26
}
