using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class PretixQuota
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("size")]
    public int? Size { get; set; }

    [JsonPropertyName("items")]
    public int[] Items { get; set; }

    [JsonPropertyName("variations")]
    public int[] Variations { get; set; }

    [JsonPropertyName("subevent")]
    public int? Subevent { get; set; }

    [JsonPropertyName("closed")]
    public bool Closed { get; set; }

    [JsonPropertyName("close_when_sold_out")]
    public bool CloseWhenSoldOut { get; set; }

    [JsonPropertyName("release_after_exit")]
    public bool ReleaseAfterExit { get; set; }

    [JsonPropertyName("available")]
    public bool Available { get; set; }

    [JsonPropertyName("available_number")]
    public int? AvailableNumber { get; set; }
}
