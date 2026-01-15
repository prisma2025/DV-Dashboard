namespace DvDashboard.Database.Utils;
public class UserRoles
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Bundesamt = "Bundesamt";
    public const string Dioezesanverantwortliche = "Dioezesanverantwortliche";
    public const string Verpflegung = "Verpflegung";
    public const string Inhalt = "Inhalt";

    public static IEnumerable<string> ToList() =>
        new List<string>() { Admin, Staff, Bundesamt, Dioezesanverantwortliche, Verpflegung, Inhalt };
}
