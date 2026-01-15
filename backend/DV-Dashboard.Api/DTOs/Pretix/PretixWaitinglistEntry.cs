using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class PretixWaitinglistEntry
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("created")]
    public string Created { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("name_parts")]
    public Dictionary<string,string> NameParts { get; set; }
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    [JsonPropertyName("phone")]
    public string? Phone { get; set; }
    [JsonPropertyName("voucher")]
    public int? Voucher { get; set; }

    [JsonPropertyName("item")]
    public int Item { get; set; }
    [JsonPropertyName("variation")]
    public int? Variation { get; set; }
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }
    [JsonPropertyName("subevent")]
    public int? Subevent { get; set; }
}
