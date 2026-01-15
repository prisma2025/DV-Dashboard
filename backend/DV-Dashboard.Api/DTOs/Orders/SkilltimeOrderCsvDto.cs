namespace DvDashboard.Api.DTOs.Orders;

public class SkilltimeOrderCsvDto
{
    public string Item { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string DioezesanverbandName { get; set; }
    public string DateOfArrival { get; set; }
    public string DateOfDeparture { get; set; }
    public string MySkillIs { get; set; } // Frage 19
    public string SkillTimeslot { get; set; } // Frage 20
    public string SkillPlace { get; set; } // Frage 21
    public string SkillContact { get; set; } // Frage 22
    public string AnotherSkill { get; set; } // Frage 23
    public string MySecondSkillIs { get; set; } // Frage 24
    public string SkillSecondTimeslot { get; set; } // Frage 25
    public string SkillSecondPlace { get; set; } // Frage 26
}
