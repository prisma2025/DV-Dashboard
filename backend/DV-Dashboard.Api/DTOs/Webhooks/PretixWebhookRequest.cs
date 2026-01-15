using System.ComponentModel;
using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Webhooks;

public class PretixWebhookRequest
{
    [JsonPropertyName("notification_id")]
    public int NotificationId { get; set; }
    [JsonPropertyName("organizer")]
    [DefaultValue("dpsg")]
    public string Organizer { get; set; }
    [JsonPropertyName("event")]
    [DefaultValue("prisma")]
    public string Event { get; set; }
    [JsonPropertyName("code")]
    public string Code { get; set; }

    [JsonPropertyName("action")]
    [DefaultValue("pretix.event.order.placed")]
    public string Action { get; set; }
}
