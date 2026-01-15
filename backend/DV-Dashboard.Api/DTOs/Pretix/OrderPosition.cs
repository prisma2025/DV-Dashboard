using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class OrderPosition
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("order")]
    public string OrderCode { get; set; }

    [JsonPropertyName("positionid")]
    public int PositionId { get; set; }

    [JsonPropertyName("canceled")]
    public bool Canceled { get; set; }

    [JsonPropertyName("item")]
    public int Item { get; set; }

    [JsonPropertyName("variation")]
    public int? Variation { get; set; }

    [JsonPropertyName("price")]
    public string Price { get; set; }

    [JsonPropertyName("attendee_name")]
    public string AttendeeName { get; set; }

    [JsonPropertyName("attendee_name_parts")]
    public Dictionary<string, string> AttendeeNameParts { get; set; }

    [JsonPropertyName("attendee_email")]
    public string AttendeeEmail { get; set; }

    [JsonPropertyName("company")]
    public string Company { get; set; }

    [JsonPropertyName("street")]
    public string Street { get; set; }

    [JsonPropertyName("zipcode")]
    public string Zipcode { get; set; }

    [JsonPropertyName("city")]
    public string City { get; set; }

    [JsonPropertyName("country")]
    public string Country { get; set; }

    [JsonPropertyName("state")]
    public string State { get; set; }

    [JsonPropertyName("tax_rate")]
    public string TaxRate { get; set; }

    [JsonPropertyName("tax_rule")]
    public object TaxRule { get; set; }

    [JsonPropertyName("tax_value")]
    public string TaxValue { get; set; }

    [JsonPropertyName("secret")]
    public string Secret { get; set; }

    [JsonPropertyName("checkins")]
    public List<Checkin> Checkins { get; set; }

    [JsonPropertyName("print_logs")]
    public List<PrintLog> PrintLogs { get; set; }

    [JsonPropertyName("answers")]
    public List<Answer> Answers { get; set; }

    [JsonPropertyName("downloads")]
    public List<Download> Downloads { get; set; }
}
