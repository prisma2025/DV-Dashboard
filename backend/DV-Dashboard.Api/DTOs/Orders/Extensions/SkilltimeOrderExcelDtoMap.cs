namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class SkilltimeOrderExcelDtoMap
{
    public static Dictionary<string, Func<SkilltimeOrderCsvDto, string>> GetMapping()
    {
        return new Dictionary<string, Func<SkilltimeOrderCsvDto, string>>
        {
            { "Art", o => o.Item },
            { "E-Mail", o => o.Email },
            { "Name", o => o.Name },
            { "Diözesanverband", o => o.DioezesanverbandName },
            { "Anreisedatum", o => o.DateOfArrival },
            { "Abreisedatum", o => o.DateOfDeparture },
            { "Mein Skill ist", o => o.MySkillIs },
            { "Zeitslot", o => o.SkillTimeslot },
            { "Wunsch-Ort", o => o.SkillPlace },
            { "Kontakt", o => o.SkillContact },
            { "Möchte weiteren Skill anbieten", o => o.AnotherSkill },
            { "Mein 2. Skill ist", o => o.MySecondSkillIs },
            { "Zeitslot 2", o => o.SkillSecondTimeslot },
            { "Wunschort 2", o => o.SkillSecondPlace },
        };
    }
}

