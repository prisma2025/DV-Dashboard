using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class Payment
{
    [JsonPropertyName("local_id")]
    public int LocalId { get; set; }

    [JsonPropertyName("state")]
    public string State { get; set; }

    [JsonPropertyName("amount")]
    public string Amount { get; set; }

    [JsonPropertyName("created")]
    public DateTime Created { get; set; }

    [JsonPropertyName("payment_date")]
    public DateTime? PaymentDate { get; set; }

    [JsonPropertyName("payment_url")]
    public string PaymentUrl { get; set; }

    [JsonPropertyName("details")]
    public object Details { get; set; }

    [JsonPropertyName("provider")]
    public string Provider { get; set; }
}
