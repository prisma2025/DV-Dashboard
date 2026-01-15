using DvDashboard.Api.DTOs.Bars;

namespace DvDashboard.Api.Utils;

public static class PrismaBars
{
    private static List<Bar> _bars = [
        new()
        {
            Name="Besetzte Bar",
            Id=39
        },
        new()
        {
            Name="Saint Georges",
            Id=40
        },
        new()
        {
            Name="Elbperle",
            Id=2743
        },
        new()
        {
            Name="Roveresso",
            Id=49
        },
        new()
        {
            Name="Ruhrpottkneipe Mäggys Eck",
            Id=42
        },
        new()
        {
            Name="Rheinisches Eck",
            Id=47
        },
        new()
        {
            Name="Bündische Bar",
            Id=44
        },
        new()
        {
            Name="Breakfast Bay (International)",
            Id=43
        },
        new()
        {
            Name="Biergarten Eden",
            Id=45
        },
        new()
        {
            Name="Suri",
            Id=50
        },
        new()
        {
            Name="Zum flotten Brett",
            Id=2744
        },
    ];

    public static List<Bar> GetAll()
    {
        return _bars;
    }

    public static Bar? GetById(int id)
    {
        return _bars.Where(b => b.Id == id).FirstOrDefault();
    }
}
