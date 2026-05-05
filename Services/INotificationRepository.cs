using Yaj.CustomerNotificationsService.Models;

namespace Yaj.CustomerNotificationsService.Services;

public interface INotificationRepository
{
    IReadOnlyList<ShipmentNotification> GetNotifications();
    ShipmentNotification? GetNotification(Guid id);
    void AddNotification(ShipmentNotification notification);
    void UpdateNotification(ShipmentNotification notification);

    IReadOnlyList<WebhookSubscription> GetWebhooks();
    WebhookSubscription? GetWebhook(Guid id);
    void AddWebhook(WebhookSubscription subscription);
    void DisableWebhook(Guid id);
    void RecordWebhookAttempt(Guid webhookId, bool successful);
}
