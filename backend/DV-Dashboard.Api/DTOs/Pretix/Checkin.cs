using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class Checkin
{
    [JsonPropertyName("list")]
    public int List { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("datetime")]
    public DateTime DateTime { get; set; }

    [JsonPropertyName("auto_checked_in")]
    public bool AutoCheckedIn { get; set; }
}
