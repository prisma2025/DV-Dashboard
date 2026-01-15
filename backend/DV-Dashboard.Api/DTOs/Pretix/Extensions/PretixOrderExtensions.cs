using DvDashboard.Api.Database.Entities;
using DvDashboard.Api.Utils;

namespace DvDashboard.Api.DTOs.Pretix.Extensions;

public static class PretixOrderExtensions
{
    public static List<PrismaOrder> ToPrismaOrders(this PretixOrder order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        if (order.Positions == null || !order.Positions.Any())
            return new List<PrismaOrder>();

        List<PrismaOrder> result = new List<PrismaOrder>();
        foreach (var position in order.Positions)
        {
            var answers = position.Answers ?? new List<Answer>();
            var dvId = answers.Where(a => a.Question == 47).FirstOrDefault()?.Options?.FirstOrDefault();
            var dvName = answers.Where(a => a.Question == 47).FirstOrDefault()?.AnswerText;

            if (dvId == null)
            {
                dvId = order.Positions[0].Answers.Where(a => a.Question == 47).FirstOrDefault()?.Options?.FirstOrDefault();
                dvName = order.Positions[0].Answers.Where(a => a.Question == 47).FirstOrDefault()?.AnswerText;
            }

            if(dvId == null)
            {
                dvId = 70;
                dvName = "Gast";
            }

            var dateOfArrivalQuestionNr = 0;
            var dateOfDepartureQuestionNr = 0;

            var item = order.Positions[0].Item;
            switch (item)
            {
                case ItemTypes.TEILNEHMER:
                case ItemTypes.GAST_MITUEBERNACHTUNG:
                    dateOfArrivalQuestionNr = 15;
                    dateOfDepartureQuestionNr = 16;
                    break;
                case ItemTypes.PROJEKTTEAM:
                case ItemTypes.PROJEKTHELFER:
                case ItemTypes.BARHELFER:
                case ItemTypes.DIOEZESANHELFER:
                case ItemTypes.AUF_ABBAUHELFER:
                    dateOfArrivalQuestionNr = 28;
                    dateOfDepartureQuestionNr = 29;
                    break;
                case ItemTypes.GAST_OHNEUEBERNACHTUNG:
                    dateOfArrivalQuestionNr = 31;
                    dateOfDepartureQuestionNr = 31;
                    break;
            }

            var arrivalAnswer = order.Positions[0].Answers.FirstOrDefault(a => a.Question == dateOfArrivalQuestionNr);
            var departureAnswer = order.Positions[0].Answers.FirstOrDefault(a => a.Question == dateOfDepartureQuestionNr);

            DateTime dateOfArrival = item == ItemTypes.GAST_OHNEUEBERNACHTUNG
                ? ParseSingleDate(arrivalAnswer?.Options, false)
                : ParseDate(arrivalAnswer?.AnswerText);

            DateTime dateOfDeparture = item == ItemTypes.GAST_OHNEUEBERNACHTUNG
                ? ParseSingleDate(departureAnswer?.Options, true)
                : ParseDate(departureAnswer?.AnswerText);

            result.Add(new PrismaOrder
            {
                Code = position.OrderCode,
                OrderDate = ParseDate(order.DateTime),
                Status = order.Status,
                Item = position.Item,
                Email = order.Email,
                Phone = order.Phone,
                Name = position.AttendeeName,
                Street = position.Street,
                ZipCode = position.Zipcode,
                City = position.City,
                IsCheckedIn = position.Checkins?.Where(c => c.List == 1).Count() > 0,
                DateOfBirth = answers.Where(a => a.Question == 152).FirstOrDefault()?.AnswerText ?? string.Empty,
                MembershipNumber = answers.Where(a => a.Question == 1).FirstOrDefault()?.AnswerText ?? string.Empty,
                DioezesanverbandId = dvId.Value,
                DioezesanverbandName = dvName ?? "",
                Group = answers.Where(a => a.Question >= 48 && a.Question <= 72).FirstOrDefault()?.AnswerText ?? string.Empty,
                GroupOther = answers.Where(a => a.Question == 36 || a.Question == 73).FirstOrDefault()?.AnswerText ?? string.Empty,
                FoodType = answers.Where(a => a.Question == 2).FirstOrDefault()?.AnswerText ?? string.Empty,
                HasAllergiesOrDietaryRules = answers.Where(a => a.Question == 13).FirstOrDefault()?.AnswerText == "True",
                DietaryRule = ParseDietaryRule(
                    answers.Where(a => a.Question == 147).FirstOrDefault()?.AnswerText ?? string.Empty,
                    answers.Where(a => a.Question == 148).FirstOrDefault()?.AnswerText ?? string.Empty),
                AllergiesOthers = answers.Where(a => a.Question == 4).FirstOrDefault()?.AnswerText ?? string.Empty,
                ToBeContactedForFoodReasons = answers.Where(a => a.Question == 150).FirstOrDefault()?.AnswerText == "True",
                Comments = answers.Where(a => a.Question == 46).FirstOrDefault()?.AnswerText ?? string.Empty,
                DateOfArrival = dateOfArrival,
                DateOfDeparture = dateOfDeparture,
                TransportationMethod = answers.Where(a => a.Question == 159).FirstOrDefault()?.AnswerText ?? string.Empty,
                Allergies = ParseAllergies(answers.Where(a => a.Question == 3).FirstOrDefault()?.OptionIdentifiers ?? new List<string>()),
                
                // Staff
                BarId = answers.Where(a => a.Question == 27).FirstOrDefault()?.Options.FirstOrDefault(),
                BarName = GetBarName(answers.Where(a => a.Question == 27).FirstOrDefault()?.Options.FirstOrDefault()),
                WorkingGroup = answers.Where(a => a.Question == 156).FirstOrDefault()?.AnswerText, // Frage 156
                AssignedTask = answers.Where(a => a.Question == 32).FirstOrDefault()?.AnswerText, // Frage 32
                AssignedTaskOther = answers.Where(a => a.Question == 33).FirstOrDefault()?.AnswerText, // Frage 33
                MedicalSkills = answers.Where(a => a.Question == 143).FirstOrDefault()?.AnswerText == "True",// Frage 143
                CanDriveLoader = answers.Where(a => a.Question == 144).FirstOrDefault()?.AnswerText == "True",// Frage 144
                CanDriveForklift = answers.Where(a => a.Question == 145).FirstOrDefault()?.AnswerText == "True",// Frage 145
                CanLeadGroups = answers.Where(a => a.Question == 146).FirstOrDefault()?.AnswerText == "True",// Frage 146
                SkillsOther = answers.Where(a => a.Question == 34).FirstOrDefault()?.AnswerText,// Frage 34
                FirstMealOnSite = ParseMealName(answers.Where(a => a.Question == 242).FirstOrDefault()?.AnswerText), // Frage 242
                LastMealOnSite = ParseMealName(answers.Where(a => a.Question == 243).FirstOrDefault()?.AnswerText), // Frage 243

                // Unterstuetzung
                DrugCooling = answers.Where(a => a.Question == 9).FirstOrDefault()?.AnswerText == "True",// Frage 9
                SupportNeeded = answers.Where(a => a.Question == 7).FirstOrDefault()?.AnswerText,// Frage 7

                // Skills
                WantToSpreadMyDiversity = answers.Where(a => a.Question == 18).FirstOrDefault()?.AnswerText,// Frage 18
                MySkillIs = answers.Where(a => a.Question == 19).FirstOrDefault()?.AnswerText,// Frage 19
                SkillTimeslot = answers.Where(a => a.Question == 20).FirstOrDefault()?.AnswerText,// Frage 20
                SkillPlace = answers.Where(a => a.Question == 21).FirstOrDefault()?.AnswerText,// Frage 21
                SkillContact = answers.Where(a => a.Question == 22).FirstOrDefault()?.AnswerText,// Frage 22
                AnotherSkill = answers.Where(a => a.Question == 23).FirstOrDefault()?.AnswerText == "True",// Frage 23
                MySecondSkillIs = answers.Where(a => a.Question == 24).FirstOrDefault()?.AnswerText,// Frage 24
                SkillSecondTimeslot = answers.Where(a => a.Question == 25).FirstOrDefault()?.AnswerText,// Frage 25
                SkillSecondPlace = answers.Where(a => a.Question == 26).FirstOrDefault()?.AnswerText,// Frage 26
            });
        }

        return result;
    }

    private static string GetBarName(int? barId)
    {
        if(barId == null)
        {
            return "";
        }

        var bar = PrismaBars.GetById(barId.Value);

        if(bar == null)
        {
            return "";
        }

        return bar.Name;
    }

    public static IEnumerable<PrismaOrder> ToPrismaOrderList(this IEnumerable<PretixOrder> orders)
    {
        return orders.SelectMany(message => message.ToPrismaOrders());
    }

    private static string ParseDietaryRule(string dietaryRule, string dietaryRuleOther)
    {
        if(dietaryRule.Trim() == "ja, weitere" || dietaryRule.Trim() == "yes, other")
        {
            return dietaryRuleOther;
        }
        else if(dietaryRule.Trim() == "no")
        {
            return "nein";
        }
        else
        {
            return dietaryRule;
        }
    }

    private static string? ParseMealName(string? mealName)
    {
        switch (mealName)
        {
            case "Breakfast":
            case "Frühstück":
                return "Frühstück";
            case "Lunch":
            case "Mittagessen":
                return "Mittagessen";
            case "Dinner":
            case "Abendessen":
                return "Abendessen";
            case "None":
            case "Keine":
                return "Keine";
            case null:
            default:
                return null;
        }
    }
    private static List<string> ParseAllergies(List<string> allergiesAnswerCodes)
    {
        var allergies = new List<string>();

        if(allergiesAnswerCodes.Count > 0)
        {
            foreach(var code in allergiesAnswerCodes)
            {
                switch (code)
                {
                    case "ZSFWU3TA":
                        allergies.Add("Glutenhaltiges Getreide");
                        break;
                    case "YQCZRD7L":
                        allergies.Add("Eier");
                        break;
                    case "AKJE3RYX":
                        allergies.Add("Erdnüsse");
                        break;
                    case "":
                        allergies.Add("");
                        break;
                    case "MBFEQNRV":
                        allergies.Add("Fisch");
                        break;
                    case "KSYL3H9V":
                        allergies.Add("Krebstiere");
                        break;
                    case "HZWJMLJX":
                        allergies.Add("Laktose");
                        break;
                    case "XAPJJ7XE":
                        allergies.Add("Milch (sonstige)");
                        break;
                    case "YSL3QMCJ":
                        allergies.Add("Lupine");
                        break;
                    case "NSDDBZST":
                        allergies.Add("Schalenfrüchte (auch Nüsse)");
                        break;
                    case "XKMNT3MJ":
                        allergies.Add("Schwefeldioxid/Sulfite");
                        break;
                    case "GXVLDYAW":
                        allergies.Add("Sellerie");
                        break;
                    case "P7MQE3CB":
                        allergies.Add("Senf");
                        break;
                    case "GFSU7WXN":
                        allergies.Add("Sesamsamen");
                        break;
                    case "NRRWKSHG":
                        allergies.Add("Soja");
                        break;
                    case "TE8BNSAS":
                        allergies.Add("Weichtiere");
                        break;
                    case "RG7VHHU9":
                        allergies.Add("Zöliakie");
                        break;
                    case "SDTVH8QM":
                        allergies.Add("Fructose");
                        break;
                    case "FCLUZGWA":
                        allergies.Add("Pilze");
                        break;
                    case "DPWVZMEZ":
                        allergies.Add("Ananas");
                        break;
                    case "ZQ8GXEFA":
                        allergies.Add("Paprika");
                        break;
                    case "WFUP93CL":
                        allergies.Add("Haselnuss");
                        break;
                    case "VCDZHBNV":
                        allergies.Add("Walnuss");
                        break;
                    case "KKKCLJWQ":
                        allergies.Add("Mais");
                        break;
                    case "YUEMUKLC":
                        allergies.Add("Kiwi");
                        break;
                    case "JHBD3BAP":
                        allergies.Add("Knoblauch");
                        break;
                    case "RYHK8RTH":
                        allergies.Add("Apfel");
                        break;
                    case "77PET3CB":
                        allergies.Add("Birne");
                        break;
                    case "8YQR7MF7":
                        allergies.Add("Karotte");
                        break;
                    case "L3V8G3JE":
                        allergies.Add("Zwiebel");
                        break;
                    case "R7B8DFQF":
                        allergies.Add("Orange");
                        break;
                    case "8HQZ9MQR":
                        allergies.Add("Schokolade");
                        break;
                    case "W8MG37NH":
                        allergies.Add("Kokosnuss");
                        break;
                    case "QN3NSPJC":
                        allergies.Add("Kirsche");
                        break;
                    case "QVGAQ73V":
                        allergies.Add("Banane");
                        break;
                    case "GKAAYH8Z":
                        allergies.Add("Curry");
                        break;
                    case "KHF7YKGS":
                        allergies.Add("Zitrusfrüchte");
                        break;
                    case "3BGDBT8G":
                        allergies.Add("Tomate");
                        break;
                    case "U8HKAKLG":
                        allergies.Add("Linsen");
                        break;
                    case "XJ3UAWPN":
                        allergies.Add("Erdbeere");
                        break;
                    case "ASVLSVPT":
                        allergies.Add("Ingwer");
                        break;
                    case "HCTGX9LR":
                        allergies.Add("Kichererbsen");
                        break;
                    case "LJZ9KNNW":
                        allergies.Add("Kern/Steinobst");
                        break;
                    case "BX7T9NTM":
                        allergies.Add("Sorbit");
                        break;
                    case "KLWEYH98":
                        allergies.Add("Traube/Rosine");
                        break;
                    case "9WHTHNWR":
                        allergies.Add("Zucchini");
                        break;
                    case "TWCFSENJ":
                        allergies.Add("Weizen");
                        break;
                    case "8WXHXLLQ":
                        allergies.Add("Brokkoli");
                        break;
                    case "DWGHT8QG":
                        allergies.Add("Chili");
                        break;
                    case "TLZHDSMM":
                        allergies.Add("Dill");
                        break;
                    case "77ND7PWD":
                        allergies.Add("Rote Beete");
                        break;
                    case "PUVMFEA3":
                        allergies.Add("Schweinefleisch");
                        break;
                    case "9Q3EALP7":
                        allergies.Add("Feigen");
                        break;
                    case "QFMQSNMS":
                        allergies.Add("Buchweizenmehl");
                        break;
                    case "XRME9XPM":
                        allergies.Add("Koriander");
                        break;
                    case "JG7ZG3HA":
                        allergies.Add("Geflügel");
                        break;
                    case "7793HXMC":
                        allergies.Add("Thunfisch");
                        break;
                    case "ZMFNVMXT":
                        allergies.Add("Obst");
                        break;
                    case "QQ7WN9ND":
                        allergies.Add("Grapefruit");
                        break;
                    case "VTRUEE7V":
                        allergies.Add("Hafer");
                        break;
                    case "WFLNR9EV":
                        allergies.Add("Histamin");
                        break;
                    case "3TSHVFMJ":
                        allergies.Add("Hülsenfrüchte");
                        break;
                    case "XZSPTHAN":
                        allergies.Add("Kartoffeln");
                        break;
                    case "KSKPGH73":
                        allergies.Add("Honig");
                        break;
                    case "DDGNU7C8":
                        allergies.Add("Käse");
                        break;
                    case "HSEMJCRF":
                        allergies.Add("Kürbiskerne");
                        break;
                    case "LENQ7FCD":
                        allergies.Add("Mandeln");
                        break;
                    case "9ZSX8MLM":
                        allergies.Add("Reis");
                        break;
                    case "TCKWQBNN":
                        allergies.Add("Oliven");
                        break;
                    case "VHTUVUUH":
                        allergies.Add("Maisstärke");
                        break;
                    case "NDBPH3PD":
                        allergies.Add("Mandarine");
                        break;
                    case "DZ9SDBAG":
                        allergies.Add("Milchprotein");
                        break;
                    case "DQ3D3PPH":
                        allergies.Add("Blutorange");
                        break;
                    case "JJAWHCFX":
                        allergies.Add("Paranuss");
                        break;
                    case "NTFAF7XK":
                        allergies.Add("Quinoa");
                        break;
                    case "Z9SKJ9VQ":
                        allergies.Add("Roggen");
                        break;
                    case "3LRDC3SQ":
                        allergies.Add("Gemüse");
                        break;
                    case "FGBJLCNH":
                        allergies.Add("Mango");
                        break;
                    case "L9J8XR9T":
                        allergies.Add("Macadamia");
                        break;
                    case "H8DZWFCN":
                        allergies.Add("Rucola");
                        break;
                    case "8MAYPQFW":
                        allergies.Add("Sonnenblumenkerne");
                        break;
                    case "NHR7PQR9":
                        allergies.Add("Zucker");
                        break;
                    case "EUAXP3MZ":
                        allergies.Add("Konservierungsstoffe");
                        break;
                    case "DBVVCWHM":
                        allergies.Add("Zimt");
                        break;
                    case "BNC7YT8T":
                        allergies.Add("Cumarin");
                        break;
                    case "9DWFTGHV":
                        allergies.Add("Spinat");
                        break;
                    case "Q7G9XMYY":
                        allergies.Add("Sahne");
                        break;
                    default:
                        break;
                }
            }
        }

        return allergies;
    }

    private static DateTime ParseDate(string? dateText)
    {
        var dt = DateTime.TryParse(dateText, out var date) ? date : (DateTime?)null;
        
        if(dt == null)
        {
            return DateTime.MinValue;
        }

        return dt.Value.ToUniversalTime();
    }

    private static DateTime ParseSingleDate(List<int>? options, bool takeLast)
    {
        if(options == null)
        {
            return DateTime.MinValue;
        }

        var option = takeLast ? options.OrderDescending().First() : options.Order().First();

        switch (option)
        {
            case 51:
                return new DateTime(2025, 4, 30).ToUniversalTime();
            case 52:
                return new DateTime(2025, 5, 1).ToUniversalTime();
            case 53:
                return new DateTime(2025, 5, 2).ToUniversalTime();
            case 54:
                return new DateTime(2025, 5, 3).ToUniversalTime();
            case 55:
                return new DateTime(2025, 5, 4).ToUniversalTime();
            default:
                return DateTime.MinValue;
        }
    }
}
