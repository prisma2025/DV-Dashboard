using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Api.DTOs.Pretix.Extensions;

public static class MerchOrderExtensions
{
    public static List<MerchOrder> ToMerchOrders(this PretixOrder order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        if (order.Positions == null || !order.Positions.Any())
            return new List<MerchOrder>();

        List<MerchOrder> result = new List<MerchOrder>();
        foreach (var position in order.Positions)
        {
            result.Add(new MerchOrder
            {
                Code = position.OrderCode,
                OrderDate = ParseDate(order.DateTime),
                Status = position.Canceled ? "c" : order.Status,
                Item = position.Item,
                Email = order.Email,
                ArticleName = ItemIdToArticleName(position.Item),
                Variation = position.Variation,
                VariationName = position.Variation == null ? null : VariationIdToVariationName(position.Variation.Value),
                IsPackage = position.Item == 42 || position.Item == 43,
                BelongsToPackage = false,
                PackageArticles = (position.Item != 42 && position.Item != 43) ? null : GetPackageArticlesForPosition(position, ParseDate(order.DateTime), order.Status, order.Email),
            });
        }

        return result;
    }

    private static List<MerchOrder> GetPackageArticlesForPosition(OrderPosition position, DateTime orderDate, string status, string email)
    {
        var packageArticles = new List<MerchOrder>();

        // Add Becher
        packageArticles.Add(new MerchOrder()
        {
            Code = position.OrderCode,
            OrderDate = orderDate,
            Status = status,
            Item = 36,
            Email = email,
            ArticleName = "Becher",
            Variation = null,
            VariationName = null,
            IsPackage = false,
            BelongsToPackage = true,
            PackageArticles = null,
        });

        // Add Halstuch (only if is Prisma-Paket // position.Item == 42)
        if(position.Item == 42)
        {
            packageArticles.Add(new MerchOrder()
            {
                Code = position.OrderCode,
                OrderDate = orderDate,
                Status = status,
                Item = 38,
                Email = email,
                ArticleName = "Halstuch",
                Variation = null,
                VariationName = null,
                IsPackage = false,
                BelongsToPackage = true,
                PackageArticles = null,
            });
        }

        // Add T-Shirt
        packageArticles.Add(new MerchOrder()
        {
            Code = position.OrderCode,
            OrderDate = orderDate,
            Status = status,
            Email = email,
            Item = QuestionIdentifierToShirtItemId(position.Answers?.FirstOrDefault(a => a.Question == 153)?.OptionIdentifiers?.FirstOrDefault()),
            ArticleName = position.Answers?.FirstOrDefault(a => a.Question == 153)?.AnswerText ?? "",
            Variation = QuestionIdentifierToShirtVariationId(position.Answers?.FirstOrDefault(a => a.Question == 154)?.OptionIdentifiers?.FirstOrDefault()),
            VariationName = position.Answers?.FirstOrDefault(a => a.Question == 154)?.AnswerText,
            IsPackage = false,
            BelongsToPackage = true,
            PackageArticles = null,
        });

        // Add Socken
        packageArticles.Add(new MerchOrder()
        {
            Code = position.OrderCode,
            OrderDate = orderDate,
            Status = status,
            Item = 35,
            Email = email,
            ArticleName = "Socken",
            Variation = QuestionIdentifierToSockenVariationId(position.Answers?.FirstOrDefault(a => a.Question == 155)?.OptionIdentifiers?.FirstOrDefault()),
            VariationName = position.Answers?.FirstOrDefault(a => a.Question == 155)?.AnswerText,
            IsPackage = false,
            BelongsToPackage = true,
            PackageArticles = null,
        });

        return packageArticles;
    }

    private static int? QuestionIdentifierToShirtVariationId(string? optionIdentifier)
    {
        return optionIdentifier switch
        {
            "7NX9VFST" => 33, // S uni
            "FAU7V8LU" => 45,  // M uni
            "MS93ATL3" => 46, // L uni
            "WLU8LUFM" => 47, // XL uni
            "VUMBKTCB" => 48, // XXL uni
            "3QLDHWG7" => 49, // XXXL uni
            "3NATCP8U" => 60, // XS tail
            "LHHFFEYA" => 61, // S tail
            "LR38YTNE" => 62, // M tail
            "KFFBTZNC" => 63, // L tail
            "KBRTFRHP" => 64, // XL tail
            "PKDQXCRS" => 65, // XXL tail
            _ => -1,
        };
    }

    private static int QuestionIdentifierToShirtItemId(string? optionIdentifier)
    {
        return optionIdentifier switch
        {
            "EZGTDSY9" => 33, // Basic Schwarz
            "QM9FJKDK" => 39, // Basic weiß
            "DM9BBUER" => 34, // Design Schwarz
            "PJWJDCV9" => 40, // Design weiß
            _ => -1,
        };
    }

    public static IEnumerable<MerchOrder> ToMerchOrderList(this IEnumerable<PretixOrder> orders)
    {
        return orders.SelectMany(message => message.ToMerchOrders());
    }

    public static int QuestionIdentifierToSockenVariationId(string? optionIdentifier)
    {
        return optionIdentifier switch
        {
            "JWP9KCXS" => 35,
            "3CCGYY9H" => 36,
            "PFVAHCHM" => 37,
            _ => -1,
        };
    }

    public static string ItemIdToArticleName(int itemId)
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

    public static string VariationIdToVariationName(int variationId)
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
