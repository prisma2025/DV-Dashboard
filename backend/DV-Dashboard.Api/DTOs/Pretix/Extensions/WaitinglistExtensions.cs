using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Pretix.Extensions;

public static class WaitinglistExtensions
{
    public static WaitinglistEntry ToWaitinglistEntry(this PretixWaitinglistEntry entry)
    {
        if (entry == null)
            throw new ArgumentNullException(nameof(entry));

        WaitinglistEntry result = new()
        {
            CreatedDate = ParseDate(entry.Created),
            Item = entry.Item,
            Email = entry.Email,
            ArticleName = ItemIdToArticleName(entry.Item),
            Variation = entry.Variation,
            VariationName = entry.Variation == null ? null : VariationIdToVariationName(entry.Variation.Value),
            IsPackage = entry.Item == 42 || entry.Item == 43
        };

        return result;
    }

    public static IEnumerable<WaitinglistEntry> ToWaitinglistEntryList(this IEnumerable<PretixWaitinglistEntry> entries)
    {
        return entries.Select(e => e.ToWaitinglistEntry());
    }


    private static string ItemIdToArticleName(int itemId)
    {
        return itemId switch
        {
            42 => "Prisma-Paket",
            43 => "Helfer*innen-Paket",
            38 => "Halstuch",
            33 => "T-Shirt - Basic (Schwarz)",
            39 => "T-Shirt - Basic (weiß)",
            34 => "T-Shirt - Design (schwarz)",
            40 => "T-Shirt - Design (weiß)",
            35 => "Socken",
            36 => "Becher",
            _ => "Fehler - Unbekannte Artikel-ID",
        };
    }

    private static string VariationIdToVariationName(int variationId)
    {
        switch (variationId)
        {
            case 33:
            case 38:
            case 34:
            case 39:
                return "S (unisex)";
            case 45:
            case 50:
            case 55:
            case 40:
                return "M (unisex)";
            case 46:
            case 51:
            case 56:
            case 41:
                return "L (unisex)";
            case 47:
            case 52:
            case 57:
            case 42:
                return "XL (unisex)";
            case 48:
            case 53:
            case 58:
            case 43:
                return "XXL (unisex)";
            case 49:
            case 54:
            case 59:
            case 44:
                return "XXXL (unisex)";
            case 60:
            case 66:
            case 72:
            case 78:
                return "XS (tailliert)";
            case 61:
            case 67:
            case 73:
            case 79:
                return "S (tailliert)";
            case 62:
            case 68:
            case 74:
            case 80:
                return "M (tailliert)";
            case 63:
            case 69:
            case 75:
            case 81:
                return "L (tailliert)";
            case 64:
            case 70:
            case 76:
            case 82:
                return "XL (tailliert)";
            case 65:
            case 71:
            case 77:
            case 83:
                return "XXL (tailliert)";
            case 35:
                return "Größe: 35-38";
            case 36:
                return "Größe: 39-42";
            case 37:
                return "Größe: 43-46";
            default:
                return "Fehler - unbekannte Varianten-ID";
        }
    }

    private static DateTime ParseDate(string? dateText)
    {
        var dt = DateTime.TryParse(dateText, out var date) ? date : (DateTime?)null;

        if (dt == null)
        {
            return DateTime.MinValue;
        }

        return dt.Value.ToUniversalTime();
    }
}
