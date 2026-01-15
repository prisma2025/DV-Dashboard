using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class PretixOrder
{
    [JsonPropertyName("code")]
    public string Code { get; set; }

    [JsonPropertyName("event")]
    public string Event { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("testmode")]
    public bool TestMode { get; set; }

    [JsonPropertyName("secret")]
    public string Secret { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; }

    [JsonPropertyName("phone")]
    public string Phone { get; set; }

    [JsonPropertyName("customer")]
    public string Customer { get; set; }

    [JsonPropertyName("locale")]
    public string Locale { get; set; }

    [JsonPropertyName("sales_channel")]
    public string SalesChannel { get; set; }

    [JsonPropertyName("datetime")]
    public string DateTime { get; set; }

    [JsonPropertyName("expires")]
    public DateTime Expires { get; set; }

    [JsonPropertyName("last_modified")]
    public DateTime LastModified { get; set; }

    [JsonPropertyName("payment_date")]
    public DateTime? PaymentDate { get; set; }

    [JsonPropertyName("payment_provider")]
    public string PaymentProvider { get; set; }

    [JsonPropertyName("total")]
    public string Total { get; set; }

    [JsonPropertyName("comment")]
    public string Comment { get; set; }

    [JsonPropertyName("api_meta")]
    public object ApiMeta { get; set; }

    [JsonPropertyName("custom_followup_at")]
    public DateTime? CustomFollowupAt { get; set; }

    [JsonPropertyName("checkin_attention")]
    public bool CheckinAttention { get; set; }

    [JsonPropertyName("checkin_text")]
    public string CheckinText { get; set; }

    [JsonPropertyName("require_approval")]
    public bool RequireApproval { get; set; }

    [JsonPropertyName("valid_if_pending")]
    public bool ValidIfPending { get; set; }

    [JsonPropertyName("invoice_address")]
    public InvoiceAddress InvoiceAddress { get; set; }

    [JsonPropertyName("positions")]
    public List<OrderPosition> Positions { get; set; }

    [JsonPropertyName("fees")]
    public List<Fee> Fees { get; set; }

    [JsonPropertyName("downloads")]
    public List<Download> Downloads { get; set; }

    [JsonPropertyName("payments")]
    public List<Payment> Payments { get; set; }

    [JsonPropertyName("refunds")]
    public List<Refund> Refunds { get; set; }

    [JsonPropertyName("cancellation_date")]
    public DateTime? CancellationDate { get; set; }
}
