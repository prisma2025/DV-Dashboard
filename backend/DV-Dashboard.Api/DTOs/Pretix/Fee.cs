using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class Fee
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("fee_type")]
    public string FeeType { get; set; }

    [JsonPropertyName("value")]
    public string Value { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonPropertyName("internal_type")]
    public string InternalType { get; set; }

    [JsonPropertyName("tax_rate")]
    public string TaxRate { get; set; }

    [JsonPropertyName("tax_value")]
    public string TaxValue { get; set; }

    [JsonPropertyName("tax_rule")]
    public int? TaxRule { get; set; }

    [JsonPropertyName("canceled")]
    public bool Canceled { get; set; }
}
