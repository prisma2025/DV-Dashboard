namespace DvDashboard.Api.Utils;

public static class ItemTypes
{
    public const int TEILNEHMER = 1;
    public const int PROJEKTHELFER = 5;
    public const int BARHELFER = 20;
    public const int DIOEZESANHELFER = 23;
    public const int KIND = 44;
    public const int PROJEKTTEAM = 45;
    public const int AUF_ABBAUHELFER = 46;

    public const int GAST_OHNEUEBERNACHTUNG = 22;
    public const int GAST_MITUEBERNACHTUNG = 21;

    public static readonly List<int> FUER_DIOEZESE = [TEILNEHMER, KIND, DIOEZESANHELFER, AUF_ABBAUHELFER, GAST_MITUEBERNACHTUNG, GAST_OHNEUEBERNACHTUNG];
    public static readonly List<int> HELFENDE = [PROJEKTHELFER, BARHELFER, DIOEZESANHELFER, PROJEKTTEAM];
    public static readonly List<int> KINDER = [KIND];
    public static readonly List<int> TEILNEHMENDE_GESAMT = [TEILNEHMER, AUF_ABBAUHELFER];
    public static readonly List<int> GAESTE = [GAST_OHNEUEBERNACHTUNG, GAST_MITUEBERNACHTUNG];

    public static string getProductNameForItemId(int itemId)
    {
        switch (itemId)
        {
            case 1:
                return "Teilnehmer*in";
            case 5:
                return "Projekthelfer*in";
            case 23:
                return "Diözesanhelfer*in";
            case 20:
                return "Bar-/Café-Helfer*in";
            case 45:
                return "Projektteam";
            case 46:
                return "Auf- & Abbau-Helfer*in";
            case 44:
                return "Kind";
            case 21:
                return "Gast (mit Übernachtung)";
            case 22:
                return "Gast (ohne Übernachtung)";
            default:
                return "Sonstige";
        }
    }
}
