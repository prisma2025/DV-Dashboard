namespace DvDashboard.Api.Database.Entities;

public class PrismaOrder
{
    public Guid Id { get; set; }
    public string Code { get; set; } //positions.order
    public string Status { get; set; }
    public DateTime OrderDate { get; set; }
    public int Item { get; set; }
    public string Email { get; set; } 
    public string Phone { get; set; } //positions.phone
    public string Name { get; set; } //positions.attendee_name
    public string Street { get; set; } //positions.street
    public string ZipCode { get; set; } //positions.zipcode
    public string City { get; set; } //positions.city
    public bool IsCheckedIn { get; set; } //positions.checkins.Count() > 0
    public string DateOfBirth { get; set; } // answers where question == 152
    public string MembershipNumber { get; set; } // answers where question == 1
    public int DioezesanverbandId { get; set; } // answers where question == 47 (options.first())
    public string DioezesanverbandName { get; set; }
    public string Group { get; set; } // answers where question == 56  <-- hier noch viele weitere wegen je nach DV ???
    public string GroupOther { get; set; }
    public string FoodType { get; set; }  // answers where question == 2
    public bool HasAllergiesOrDietaryRules { get; set; }  // answers where question == 13
    public string DietaryRule { get; set; } // answers where question == 147 oder 148
    public List<string> Allergies { get; set; } // answers where question == 3
    public string AllergiesOthers { get; set; }  // answers where question == 4
    public bool ToBeContactedForFoodReasons { get; set; }  // answers where question == 150
    public DateTime DateOfArrival { get; set; }  // answers where question == 15 // 28 (Helfer)
    public DateTime DateOfDeparture { get; set; }  // answers where question == 16 // 29 (Helfer)
    public string TransportationMethod { get; set; }
    public string Comments { get; set; }  // answers where question == 46

    // Helfende
    public int? BarId { get; set; }
    public string? BarName { get; set; }
    public string? WorkingGroup { get; set; } // Frage 156
    public string? AssignedTask { get; set; } // Frage 32
    public string? AssignedTaskOther { get; set; } // Frage 33
    public bool? MedicalSkills { get; set; } // Frage 143
    public bool? CanDriveLoader { get; set; } // Frage 144
    public bool? CanDriveForklift { get; set; } // Frage 145
    public bool? CanLeadGroups { get; set; } // Frage 146
    public string? SkillsOther { get; set; } // Frage 34
    public string? FirstMealOnSite { get; set; } // Frage 242
    public string? LastMealOnSite { get; set; } // Frage 243

    // Unterstuetzung
    public bool? DrugCooling { get; set; } // Frage 9
    public string? SupportNeeded { get; set; } // Frage 7

    // Skills
    public string? WantToSpreadMyDiversity { get; set; } // Frame 18
    public string? MySkillIs { get; set; } // Frage 19
    public string? SkillTimeslot { get; set; } // Frage 20
    public string? SkillPlace { get; set; } // Frage 21
    public string? SkillContact { get; set; } // Frage 22
    public bool? AnotherSkill { get; set; } // Frage 23
    public string? MySecondSkillIs { get; set; } // Frage 24
    public string? SkillSecondTimeslot { get; set; } // Frage 25
    public string? SkillSecondPlace { get; set; } // Frage 26
}
