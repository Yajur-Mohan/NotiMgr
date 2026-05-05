namespace Yaj.CustomerNotificationsService.Models;

/// <summary>
/// Stores an external client endpoint that receives automatic shipment updates.
/// </summary>
public class WebhookSubscription
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ClientName { get; set; } = string.Empty;
    public string EndpointUrl { get; set; } = string.Empty;
    public string? Secret { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int TriggerCount { get; set; }
    public int FailedCount { get; set; }
}
