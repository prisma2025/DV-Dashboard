using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class InvoiceAddress
{
    [JsonPropertyName("last_modified")]
    public DateTime LastModified { get; set; }

    [JsonPropertyName("company")]
    public string Company { get; set; }

    [JsonPropertyName("is_business")]
    public bool IsBusiness { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("name_parts")]
    public Dictionary<string, string> NameParts { get; set; }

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

    [JsonPropertyName("internal_reference")]
    public string InternalReference { get; set; }

    [JsonPropertyName("vat_id")]
    public string VatId { get; set; }

    [JsonPropertyName("vat_id_validated")]
    public bool? VatIdValidated { get; set; }
}

