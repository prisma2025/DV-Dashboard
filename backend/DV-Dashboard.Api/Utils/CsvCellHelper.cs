using System.Text;

namespace DvDashboard.Api.Utils;

public static class CsvCellHelper
{
    /// <summary>
    /// Turn a string into a CSV cell output
    /// </summary>
    /// <param name="str">String to output</param>
    /// <returns>The CSV cell formatted string</returns>
    public static string StringToCSVCell(string str)
    {
        bool mustQuote = (str.Contains(",") || str.Contains("\"") || str.Contains("\r") || str.Contains("\n"));
        if (mustQuote)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("\"");
            foreach (char nextChar in str)
            {
                sb.Append(nextChar);
                if (nextChar == '"')
                    sb.Append("\"");
            }
            sb.Append("\"");
            return sb.ToString();
        }

        return str;
    }
}
