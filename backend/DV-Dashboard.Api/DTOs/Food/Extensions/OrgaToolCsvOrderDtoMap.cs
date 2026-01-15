using CsvHelper.Configuration;
using DvDashboard.Api.DTOs.Food;

namespace DvDashboard.Api.DTOs.Orders.Extensions;

public class OrgaToolCsvOrderDtoMap : ClassMap<OrgaToolCsvOrderDto>
{
    public OrgaToolCsvOrderDtoMap()
    {
        Map(m => m.Kennung).Name("Kennung");
        Map(m => m.Kochgruppe).Name("Kochgruppe");
        Map(m => m.Alter).Name("Alter");
        Map(m => m.Ernaehrungsweise).Name("Ernährungsweisen");
        Map(m => m.Kommentar).Name("Kommentar");
    }
}
