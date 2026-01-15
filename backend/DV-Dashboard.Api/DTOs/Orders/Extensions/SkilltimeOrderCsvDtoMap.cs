using CsvHelper.Configuration;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class SkilltimeOrderCsvDtoMap : ClassMap<SkilltimeOrderCsvDto>
{
    public SkilltimeOrderCsvDtoMap()
    {
        Map(m => m.Item).Name("Art");
        Map(m => m.Email).Name("E-Mail");
        Map(m => m.Name).Name("Name");
        Map(m => m.DateOfArrival).Name("Anreisedatum");
        Map(m => m.DateOfDeparture).Name("Abreisedatum");
        Map(m => m.MySkillIs).Name("Mein Skill ist");
        Map(m => m.SkillTimeslot).Name("Zeitslot");
        Map(m => m.SkillPlace).Name("Wunsch-Ort");
        Map(m => m.SkillContact).Name("Kontakt");
        Map(m => m.AnotherSkill).Name("Möchte weiteren Skill anbieten");
        Map(m => m.MySecondSkillIs).Name("Mein 2. Skill ist");
        Map(m => m.SkillSecondTimeslot).Name("Zeitslot 2");
        Map(m => m.SkillSecondPlace).Name("Wunschort 2");
    }
}
