using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class Download
{
    [JsonPropertyName("output")]
    public string Output { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; }
}
