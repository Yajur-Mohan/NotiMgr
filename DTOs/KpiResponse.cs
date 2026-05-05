namespace Yaj.CustomerNotificationsService.DTOs;

/// <summary>
/// Data displayed in the Customer Notifications KPI cards.
/// </summary>
public class KpiResponse
{
    public int NotificationsSent { get; set; }
    public double DeliveryRate { get; set; }
    public int WebhooksTriggered { get; set; }
}
